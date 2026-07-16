Imports EngineeringTool.Automation.Models
Imports OpenQA.Selenium

Namespace Execution
    Public NotInheritable Class FailureClassifier
        Public Function Classify(exception As Exception) As FailureCategory
            Dim automationFailure = TryCast(exception, AutomationFailureException)
            If automationFailure IsNot Nothing Then
                Return automationFailure.Category
            End If

            If TypeOf exception Is WebDriverTimeoutException Then
                Return FailureCategory.TransientTimeout
            End If

            If TypeOf exception Is StaleElementReferenceException Then
                Return FailureCategory.StaleElement
            End If

            If TypeOf exception Is NoSuchElementException Then
                Return FailureCategory.ElementNotFound
            End If

            If TypeOf exception Is IOException OrElse TypeOf exception Is UnauthorizedAccessException Then
                Return FailureCategory.ArtifactFailure
            End If

            Return FailureCategory.DriverFailure
        End Function

        Public Function IsTransient(category As FailureCategory) As Boolean
            Return category = FailureCategory.TransientTimeout OrElse
                category = FailureCategory.StaleElement
        End Function
    End Class
End Namespace

