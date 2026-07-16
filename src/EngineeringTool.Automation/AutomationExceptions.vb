Imports EngineeringTool.Automation.Models

Namespace Execution
    Public Class AutomationFailureException
        Inherits Exception

        Public Sub New(category As FailureCategory, message As String)
            MyBase.New(message)
            Me.Category = category
        End Sub

        Public ReadOnly Property Category As FailureCategory
    End Class

    Public NotInheritable Class TransientTimeoutException
        Inherits AutomationFailureException

        Public Sub New(message As String)
            MyBase.New(FailureCategory.TransientTimeout, message)
        End Sub
    End Class

    Public NotInheritable Class StaleElementAutomationException
        Inherits AutomationFailureException

        Public Sub New(message As String)
            MyBase.New(FailureCategory.StaleElement, message)
        End Sub
    End Class

    Public NotInheritable Class ElementNotFoundAutomationException
        Inherits AutomationFailureException

        Public Sub New(message As String)
            MyBase.New(FailureCategory.ElementNotFound, message)
        End Sub
    End Class

    Public NotInheritable Class UiAssertionException
        Inherits AutomationFailureException

        Public Sub New(message As String)
            MyBase.New(FailureCategory.AssertionMismatch, message)
        End Sub
    End Class

    Public NotInheritable Class ArtifactVerificationException
        Inherits AutomationFailureException

        Public Sub New(message As String)
            MyBase.New(FailureCategory.ArtifactFailure, message)
        End Sub
    End Class
End Namespace

