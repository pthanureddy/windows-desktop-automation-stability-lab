Namespace Execution
    Public NotInheritable Class FileArtifactVerifier
        Implements IArtifactVerifier

        Public Async Function VerifyAsync(path As String, expectedContent As String, cancellationToken As CancellationToken) As Task Implements IArtifactVerifier.VerifyAsync
            cancellationToken.ThrowIfCancellationRequested()

            If Not File.Exists(path) Then
                Throw New ArtifactVerificationException($"Expected output file was not created: {path}")
            End If

            Dim actualContent = Await File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(False)
            If Not String.Equals(actualContent, expectedContent, StringComparison.Ordinal) Then
                Throw New ArtifactVerificationException($"Output content mismatch for {path}")
            End If
        End Function
    End Class
End Namespace

