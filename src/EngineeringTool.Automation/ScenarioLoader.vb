Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports EngineeringTool.Automation.Models

Namespace Reporting
    Public NotInheritable Class ScenarioLoader
        Private Shared ReadOnly SerializerOptions As JsonSerializerOptions = CreateOptions()

        Public Function Load(path As String, tokens As IReadOnlyDictionary(Of String, String)) As TestScenario
            Dim json = File.ReadAllText(path)
            For Each token In tokens
                Dim tokenText = "$" & "{" & token.Key & "}"
                json = json.Replace(tokenText, token.Value, StringComparison.Ordinal)
            Next

            Dim scenario = JsonSerializer.Deserialize(Of TestScenario)(json, SerializerOptions)
            If scenario Is Nothing Then
                Throw New InvalidDataException($"Scenario could not be parsed: {path}")
            End If

            Return scenario
        End Function

        Private Shared Function CreateOptions() As JsonSerializerOptions
            Dim options = New JsonSerializerOptions With {
                .PropertyNameCaseInsensitive = True
            }
            options.Converters.Add(New JsonStringEnumConverter())
            Return options
        End Function
    End Class
End Namespace

