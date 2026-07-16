Namespace Models
    Public Enum UiCommandKind
        SetText
        Click
        AssertText
        VerifyFile
    End Enum

    Public Enum FailureCategory
        None
        TransientTimeout
        StaleElement
        ElementNotFound
        AssertionMismatch
        ArtifactFailure
        DriverFailure
    End Enum

    Public NotInheritable Class UiCommand
        Public Property Name As String = String.Empty
        Public Property Kind As UiCommandKind
        Public Property Target As String = String.Empty
        Public Property Value As String = String.Empty
    End Class

    Public NotInheritable Class TestScenario
        Public Property Name As String = String.Empty
        Public Property MaxAttempts As Integer = 2
        Public Property Commands As List(Of UiCommand) = New List(Of UiCommand)()
    End Class

    Public NotInheritable Class StepResult
        Public Property Name As String = String.Empty
        Public Property Kind As UiCommandKind
        Public Property Target As String = String.Empty
        Public Property Passed As Boolean
        Public Property Attempts As Integer
        Public Property FailureCategory As FailureCategory
        Public Property ErrorMessage As String = String.Empty
        Public Property DurationMilliseconds As Long
    End Class

    Public NotInheritable Class ExecutionReport
        Public Property ScenarioName As String = String.Empty
        Public Property StartedAtUtc As DateTimeOffset
        Public Property FinishedAtUtc As DateTimeOffset
        Public Property Passed As Boolean
        Public Property Steps As List(Of StepResult) = New List(Of StepResult)()
    End Class
End Namespace

