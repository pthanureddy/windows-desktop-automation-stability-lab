Namespace Execution
    Public NotInheritable Class SimulatedEngineeringToolDriver
        Implements IUiActionDriver

        Private ReadOnly _values As Dictionary(Of String, String) = New Dictionary(Of String, String)(StringComparer.Ordinal)

        Public Function SetTextAsync(target As String, value As String, cancellationToken As CancellationToken) As Task Implements IUiActionDriver.SetTextAsync
            cancellationToken.ThrowIfCancellationRequested()
            _values(target) = value
            Return Task.CompletedTask
        End Function

        Public Function ClickAsync(target As String, cancellationToken As CancellationToken) As Task Implements IUiActionDriver.ClickAsync
            cancellationToken.ThrowIfCancellationRequested()
            If Not String.Equals(target, "GenerateFile", StringComparison.Ordinal) Then
                Throw New ElementNotFoundAutomationException($"Unknown button: {target}")
            End If

            Dim outputPath = RequiredValue("OutputPath")
            Dim content = RequiredValue("FileContent")
            Dim directory = IO.Path.GetDirectoryName(outputPath)
            If Not String.IsNullOrWhiteSpace(directory) Then
                IO.Directory.CreateDirectory(directory)
            End If

            File.WriteAllText(outputPath, content)
            _values("StatusText") = $"File created: {outputPath}"
            Return Task.CompletedTask
        End Function

        Public Function ReadTextAsync(target As String, cancellationToken As CancellationToken) As Task(Of String) Implements IUiActionDriver.ReadTextAsync
            cancellationToken.ThrowIfCancellationRequested()
            Return Task.FromResult(RequiredValue(target))
        End Function

        Private Function RequiredValue(target As String) As String
            Dim value As String = Nothing
            If Not _values.TryGetValue(target, value) Then
                Throw New ElementNotFoundAutomationException($"No value found for UI target: {target}")
            End If

            Return value
        End Function
    End Class
End Namespace

