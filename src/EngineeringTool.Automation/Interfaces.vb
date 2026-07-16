Namespace Execution
    Public Interface IUiActionDriver
        Function SetTextAsync(target As String, value As String, cancellationToken As CancellationToken) As Task
        Function ClickAsync(target As String, cancellationToken As CancellationToken) As Task
        Function ReadTextAsync(target As String, cancellationToken As CancellationToken) As Task(Of String)
    End Interface

    Public Interface IArtifactVerifier
        Function VerifyAsync(path As String, expectedContent As String, cancellationToken As CancellationToken) As Task
    End Interface
End Namespace

