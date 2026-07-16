Imports EngineeringTool.Automation.Execution
Imports EngineeringTool.Automation.Models
Imports EngineeringTool.Automation.Reporting
Imports Xunit

Public NotInheritable Class AutomationTests
    <Fact>
    Public Sub FailureClassifierSeparatesTransientAndDeterministicFailures()
        Dim classifier = New FailureClassifier()

        Assert.Equal(FailureCategory.TransientTimeout, classifier.Classify(New TransientTimeoutException("slow UI")))
        Assert.True(classifier.IsTransient(FailureCategory.TransientTimeout))
        Assert.Equal(FailureCategory.ElementNotFound, classifier.Classify(New ElementNotFoundAutomationException("missing selector")))
        Assert.False(classifier.IsTransient(FailureCategory.ElementNotFound))
    End Sub

    <Fact>
    Public Async Function TransientTimeoutIsRetriedAndCanRecover() As Task
        Dim driver = New ScriptedDriver()
        driver.ClickFailures.Enqueue(New TransientTimeoutException("first attempt timed out"))
        Dim scenario = ScenarioWith(New UiCommand With {.Name = "Open", .Kind = UiCommandKind.Click, .Target = "OpenButton"}, 2)

        Dim report = Await CreateExecutor().ExecuteAsync(scenario, driver, CancellationToken.None)

        Assert.True(report.Passed)
        Assert.Equal(2, report.Steps.Single().Attempts)
        Assert.Equal(2, driver.ClickCount)
    End Function

    <Fact>
    Public Async Function DeterministicElementFailureIsNotRetried() As Task
        Dim driver = New ScriptedDriver()
        driver.ClickFailures.Enqueue(New ElementNotFoundAutomationException("selector missing"))
        Dim scenario = ScenarioWith(New UiCommand With {.Name = "Open", .Kind = UiCommandKind.Click, .Target = "Missing"}, 3)

        Dim report = Await CreateExecutor().ExecuteAsync(scenario, driver, CancellationToken.None)

        Assert.False(report.Passed)
        Assert.Equal(FailureCategory.ElementNotFound, report.Steps.Single().FailureCategory)
        Assert.Equal(1, driver.ClickCount)
    End Function

    <Fact>
    Public Async Function StaleElementStopsAfterConfiguredAttemptLimit() As Task
        Dim driver = New ScriptedDriver()
        driver.ClickFailures.Enqueue(New StaleElementAutomationException("stale one"))
        driver.ClickFailures.Enqueue(New StaleElementAutomationException("stale two"))
        Dim scenario = ScenarioWith(New UiCommand With {.Name = "Generate", .Kind = UiCommandKind.Click, .Target = "GenerateFile"}, 2)

        Dim report = Await CreateExecutor().ExecuteAsync(scenario, driver, CancellationToken.None)

        Assert.False(report.Passed)
        Assert.Equal(FailureCategory.StaleElement, report.Steps.Single().FailureCategory)
        Assert.Equal(2, report.Steps.Single().Attempts)
    End Function

    <Fact>
    Public Async Function AssertionMismatchIsReportedClearly() As Task
        Dim driver = New ScriptedDriver()
        driver.Values("StatusText") = "Still processing"
        Dim scenario = ScenarioWith(New UiCommand With {.Name = "Check status", .Kind = UiCommandKind.AssertText, .Target = "StatusText", .Value = "Complete"}, 2)

        Dim report = Await CreateExecutor().ExecuteAsync(scenario, driver, CancellationToken.None)

        Assert.False(report.Passed)
        Assert.Equal(FailureCategory.AssertionMismatch, report.Steps.Single().FailureCategory)
        Assert.Contains("Still processing", report.Steps.Single().ErrorMessage, StringComparison.Ordinal)
    End Function

    <Fact>
    Public Async Function GeneratedFileIsVerifiedByContent() As Task
        Dim temporaryDirectory = IO.Path.Combine(IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"))
        Dim outputPath = IO.Path.Combine(temporaryDirectory, "result.txt")
        Dim expected = "validated engineering output"
        Dim scenario = New TestScenario With {
            .Name = "Generate engineering file",
            .MaxAttempts = 2,
            .Commands = New List(Of UiCommand) From {
                New UiCommand With {.Name = "Set path", .Kind = UiCommandKind.SetText, .Target = "OutputPath", .Value = outputPath},
                New UiCommand With {.Name = "Set content", .Kind = UiCommandKind.SetText, .Target = "FileContent", .Value = expected},
                New UiCommand With {.Name = "Generate", .Kind = UiCommandKind.Click, .Target = "GenerateFile"},
                New UiCommand With {.Name = "Verify", .Kind = UiCommandKind.VerifyFile, .Target = outputPath, .Value = expected}
            }
        }

        Try
            Dim report = Await CreateExecutor().ExecuteAsync(scenario, New SimulatedEngineeringToolDriver(), CancellationToken.None)
            Assert.True(report.Passed)
            Assert.Equal(4, report.Steps.Count)
            Assert.Equal(expected, Await File.ReadAllTextAsync(outputPath))
        Finally
            If IO.Directory.Exists(temporaryDirectory) Then
                IO.Directory.Delete(temporaryDirectory, True)
            End If
        End Try
    End Function

    <Fact>
    Public Async Function MissingArtifactUsesArtifactFailureCategory() As Task
        Dim missingPath = IO.Path.Combine(IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"), "missing.txt")
        Dim scenario = ScenarioWith(New UiCommand With {.Name = "Verify", .Kind = UiCommandKind.VerifyFile, .Target = missingPath, .Value = "expected"}, 3)

        Dim report = Await CreateExecutor().ExecuteAsync(scenario, New ScriptedDriver(), CancellationToken.None)

        Assert.False(report.Passed)
        Assert.Equal(FailureCategory.ArtifactFailure, report.Steps.Single().FailureCategory)
        Assert.Equal(1, report.Steps.Single().Attempts)
    End Function

    <Fact>
    Public Sub ScenarioLoaderExpandsOutputToken()
        Dim temporaryFile = IO.Path.GetTempFileName()
        Dim tokenText = "$" & "{OUTPUT_DIR}"
        Dim json = "{""name"":""token test"",""maxAttempts"":2,""commands"":[{""name"":""verify"",""kind"":""VerifyFile"",""target"":""" & tokenText & "/file.txt"",""value"":""ok""}]}"
        File.WriteAllText(temporaryFile, json)

        Try
            Dim scenario = New ScenarioLoader().Load(temporaryFile, New Dictionary(Of String, String) From {{"OUTPUT_DIR", "C:/results"}})
            Assert.Equal("C:/results/file.txt", scenario.Commands.Single().Target)
        Finally
            File.Delete(temporaryFile)
        End Try
    End Sub

    <Fact>
    Public Async Function JsonAndMarkdownReportsContainMeasuredResults() As Task
        Dim report = New ExecutionReport With {
            .ScenarioName = "reporting",
            .StartedAtUtc = DateTimeOffset.UtcNow,
            .FinishedAtUtc = DateTimeOffset.UtcNow,
            .Passed = False,
            .Steps = New List(Of StepResult) From {
                New StepResult With {.Name = "Open", .Kind = UiCommandKind.Click, .Target = "Open", .Passed = False, .Attempts = 2, .FailureCategory = FailureCategory.TransientTimeout, .ErrorMessage = "timed out"}
            }
        }
        Dim outputPath = IO.Path.Combine(IO.Path.GetTempPath(), $"automation-report-{Guid.NewGuid():N}.json")
        Dim writer = New ReportWriter()

        Try
            Await writer.WriteJsonAsync(report, outputPath, CancellationToken.None)
            Dim json = Await File.ReadAllTextAsync(outputPath)
            Dim summary = writer.CreateFailureSummary(report)
            Assert.Contains("TransientTimeout", json, StringComparison.Ordinal)
            Assert.Contains("Retried steps: 1", summary, StringComparison.Ordinal)
            Assert.Contains("TransientTimeout: 1", summary, StringComparison.Ordinal)
        Finally
            File.Delete(outputPath)
        End Try
    End Function

    <Fact>
    Public Sub AppiumOptionsExposeWindowsCapabilitiesWithoutStartingAServer()
        Dim options = AppiumWindowsDriverAdapter.CreateOptions("C:\tools\EngineeringTool.SampleApp.exe")
        Dim capabilities = options.ToCapabilities()

        Assert.Equal("Windows", capabilities.GetCapability("platformName")?.ToString())
        Assert.Equal("Windows", capabilities.GetCapability("appium:automationName")?.ToString())
        Assert.Equal("C:\tools\EngineeringTool.SampleApp.exe", capabilities.GetCapability("appium:app")?.ToString())
    End Sub

    Private Shared Function CreateExecutor() As CommandExecutor
        Return New CommandExecutor(New FailureClassifier(), New FileArtifactVerifier())
    End Function

    Private Shared Function ScenarioWith(command As UiCommand, maxAttempts As Integer) As TestScenario
        Return New TestScenario With {
            .Name = "single command",
            .MaxAttempts = maxAttempts,
            .Commands = New List(Of UiCommand) From {command}
        }
    End Function

    Private NotInheritable Class ScriptedDriver
        Implements IUiActionDriver

        Public ReadOnly Property ClickFailures As Queue(Of Exception) = New Queue(Of Exception)()
        Public ReadOnly Property Values As Dictionary(Of String, String) = New Dictionary(Of String, String)(StringComparer.Ordinal)
        Public Property ClickCount As Integer

        Public Function SetTextAsync(target As String, value As String, cancellationToken As CancellationToken) As Task Implements IUiActionDriver.SetTextAsync
            cancellationToken.ThrowIfCancellationRequested()
            Values(target) = value
            Return Task.CompletedTask
        End Function

        Public Function ClickAsync(target As String, cancellationToken As CancellationToken) As Task Implements IUiActionDriver.ClickAsync
            cancellationToken.ThrowIfCancellationRequested()
            ClickCount += 1
            If ClickFailures.Count > 0 Then
                Throw ClickFailures.Dequeue()
            End If

            Return Task.CompletedTask
        End Function

        Public Function ReadTextAsync(target As String, cancellationToken As CancellationToken) As Task(Of String) Implements IUiActionDriver.ReadTextAsync
            cancellationToken.ThrowIfCancellationRequested()
            Dim value As String = Nothing
            If Not Values.TryGetValue(target, value) Then
                Throw New ElementNotFoundAutomationException($"Missing: {target}")
            End If

            Return Task.FromResult(value)
        End Function
    End Class
End Class

