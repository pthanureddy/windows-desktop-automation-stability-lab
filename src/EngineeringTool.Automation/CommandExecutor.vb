Imports System.Diagnostics
Imports EngineeringTool.Automation.Models

Namespace Execution
    Public NotInheritable Class CommandExecutor
        Private ReadOnly _classifier As FailureClassifier
        Private ReadOnly _artifactVerifier As IArtifactVerifier

        Public Sub New(classifier As FailureClassifier, artifactVerifier As IArtifactVerifier)
            _classifier = classifier
            _artifactVerifier = artifactVerifier
        End Sub

        Public Async Function ExecuteAsync(scenario As TestScenario, driver As IUiActionDriver, cancellationToken As CancellationToken) As Task(Of ExecutionReport)
            If scenario.MaxAttempts < 1 Then
                Throw New ArgumentOutOfRangeException(NameOf(scenario), "MaxAttempts must be at least one.")
            End If

            Dim report = New ExecutionReport With {
                .ScenarioName = scenario.Name,
                .StartedAtUtc = DateTimeOffset.UtcNow
            }

            For Each uiCommand In scenario.Commands
                Dim result = Await ExecuteCommandAsync(uiCommand, scenario.MaxAttempts, driver, cancellationToken).ConfigureAwait(False)
                report.Steps.Add(result)
                If Not result.Passed Then
                    Exit For
                End If
            Next

            report.Passed = report.Steps.Count = scenario.Commands.Count AndAlso report.Steps.All(Function(stepResult) stepResult.Passed)
            report.FinishedAtUtc = DateTimeOffset.UtcNow
            Return report
        End Function

        Private Async Function ExecuteCommandAsync(uiCommand As UiCommand, maxAttempts As Integer, driver As IUiActionDriver, cancellationToken As CancellationToken) As Task(Of StepResult)
            Dim timer = Stopwatch.StartNew()

            For attempt = 1 To maxAttempts
                Try
                    cancellationToken.ThrowIfCancellationRequested()
                    Await RunCommandAsync(uiCommand, driver, cancellationToken).ConfigureAwait(False)
                    timer.Stop()
                    Return CreateResult(uiCommand, True, attempt, FailureCategory.None, String.Empty, timer.ElapsedMilliseconds)
                Catch exception As Exception When Not TypeOf exception Is OperationCanceledException
                    Dim category = _classifier.Classify(exception)
                    If _classifier.IsTransient(category) AndAlso attempt < maxAttempts Then
                        Continue For
                    End If

                    timer.Stop()
                    Return CreateResult(uiCommand, False, attempt, category, exception.Message, timer.ElapsedMilliseconds)
                End Try
            Next

            Throw New InvalidOperationException("Command execution reached an invalid state.")
        End Function

        Private Async Function RunCommandAsync(uiCommand As UiCommand, driver As IUiActionDriver, cancellationToken As CancellationToken) As Task
            Select Case uiCommand.Kind
                Case UiCommandKind.SetText
                    Await driver.SetTextAsync(uiCommand.Target, uiCommand.Value, cancellationToken).ConfigureAwait(False)
                Case UiCommandKind.Click
                    Await driver.ClickAsync(uiCommand.Target, cancellationToken).ConfigureAwait(False)
                Case UiCommandKind.AssertText
                    Dim actualText = Await driver.ReadTextAsync(uiCommand.Target, cancellationToken).ConfigureAwait(False)
                    If Not String.Equals(actualText, uiCommand.Value, StringComparison.Ordinal) Then
                        Throw New UiAssertionException($"Expected '{uiCommand.Value}' but found '{actualText}' in {uiCommand.Target}.")
                    End If
                Case UiCommandKind.VerifyFile
                    Await _artifactVerifier.VerifyAsync(uiCommand.Target, uiCommand.Value, cancellationToken).ConfigureAwait(False)
                Case Else
                    Throw New NotSupportedException($"Unsupported command kind: {uiCommand.Kind}")
            End Select
        End Function

        Private Shared Function CreateResult(uiCommand As UiCommand, passed As Boolean, attempts As Integer, category As FailureCategory, message As String, durationMilliseconds As Long) As StepResult
            Return New StepResult With {
                .Name = uiCommand.Name,
                .Kind = uiCommand.Kind,
                .Target = uiCommand.Target,
                .Passed = passed,
                .Attempts = attempts,
                .FailureCategory = category,
                .ErrorMessage = message,
                .DurationMilliseconds = durationMilliseconds
            }
        End Function
    End Class
End Namespace
