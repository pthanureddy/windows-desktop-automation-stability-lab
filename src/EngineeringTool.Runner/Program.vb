Imports EngineeringTool.Automation.Execution
Imports EngineeringTool.Automation.Reporting

Module Program
    Public Function Main(args As String()) As Integer
        Return RunAsync(args).GetAwaiter().GetResult()
    End Function

    Private Async Function RunAsync(args As String()) As Task(Of Integer)
        If args.Length <> 2 Then
            Console.Error.WriteLine("Usage: EngineeringTool.Runner <scenario.json> <output-directory>")
            Return 2
        End If

        Dim scenarioPath = IO.Path.GetFullPath(args(0))
        Dim outputDirectory = args(1)
        IO.Directory.CreateDirectory(outputDirectory)

        Dim tokens = New Dictionary(Of String, String)(StringComparer.Ordinal) From {
            {"OUTPUT_DIR", outputDirectory.Replace("\", "\\", StringComparison.Ordinal)}
        }
        Dim loader = New ScenarioLoader()
        Dim scenario = loader.Load(scenarioPath, tokens)
        Dim executor = New CommandExecutor(New FailureClassifier(), New FileArtifactVerifier())
        Dim report = Await executor.ExecuteAsync(scenario, New SimulatedEngineeringToolDriver(), CancellationToken.None)

        Dim writer = New ReportWriter()
        Await writer.WriteJsonAsync(report, IO.Path.Combine(outputDirectory, "execution-report.json"), CancellationToken.None)
        Await File.WriteAllTextAsync(IO.Path.Combine(outputDirectory, "failure-summary.md"), writer.CreateFailureSummary(report))

        Console.WriteLine($"Scenario: {report.ScenarioName}")
        Console.WriteLine($"Result: {If(report.Passed, "PASS", "FAIL")}")
        Console.WriteLine($"Steps: {report.Steps.Count}")
        Console.WriteLine($"Report: {IO.Path.Combine(outputDirectory, "execution-report.json")}")
        Return If(report.Passed, 0, 1)
    End Function
End Module
