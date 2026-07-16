Imports System.Text
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports EngineeringTool.Automation.Models

Namespace Reporting
    Public NotInheritable Class ReportWriter
        Private Shared ReadOnly SerializerOptions As JsonSerializerOptions = CreateOptions()

        Public Async Function WriteJsonAsync(report As ExecutionReport, path As String, cancellationToken As CancellationToken) As Task
            Dim directory = IO.Path.GetDirectoryName(path)
            If Not String.IsNullOrWhiteSpace(directory) Then
                IO.Directory.CreateDirectory(directory)
            End If

            Dim json = JsonSerializer.Serialize(report, SerializerOptions)
            Await File.WriteAllTextAsync(path, json, cancellationToken).ConfigureAwait(False)
        End Function

        Public Function CreateFailureSummary(report As ExecutionReport) As String
            Dim builder = New StringBuilder()
            builder.AppendLine($"# Stability report: {report.ScenarioName}")
            builder.AppendLine()
            builder.AppendLine($"- Result: {If(report.Passed, "PASS", "FAIL")}")
            builder.AppendLine($"- Steps executed: {report.Steps.Count}")
            builder.AppendLine($"- Retried steps: {report.Steps.Where(Function(stepResult) stepResult.Attempts > 1).Count()}")
            builder.AppendLine()
            builder.AppendLine("## Failure patterns")
            builder.AppendLine()

            Dim failures = report.Steps.Where(Function(stepResult) Not stepResult.Passed).ToList()
            If failures.Count = 0 Then
                builder.AppendLine("No failures detected.")
            Else
                For Each group In failures.GroupBy(Function(stepResult) stepResult.FailureCategory)
                    builder.AppendLine($"- {group.Key}: {group.Count()}")
                Next
            End If

            Return builder.ToString()
        End Function

        Private Shared Function CreateOptions() As JsonSerializerOptions
            Dim options = New JsonSerializerOptions With {
                .WriteIndented = True
            }
            options.Converters.Add(New JsonStringEnumConverter())
            Return options
        End Function
    End Class
End Namespace
