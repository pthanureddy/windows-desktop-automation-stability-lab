Imports OpenQA.Selenium
Imports OpenQA.Selenium.Appium
Imports OpenQA.Selenium.Appium.Windows

Namespace Execution
    Public NotInheritable Class AppiumWindowsDriverAdapter
        Implements IUiActionDriver
        Implements IDisposable

        Private ReadOnly _driver As WindowsDriver

        Public Sub New(serverUri As Uri, appPath As String)
            _driver = New WindowsDriver(serverUri, CreateOptions(appPath))
        End Sub

        Public Shared Function CreateOptions(appPath As String) As AppiumOptions
            If String.IsNullOrWhiteSpace(appPath) Then
                Throw New ArgumentException("An application path or Windows app identifier is required.", NameOf(appPath))
            End If

            Dim options = New AppiumOptions With {
                .PlatformName = "Windows",
                .AutomationName = "Windows",
                .App = appPath,
                .DeviceName = "WindowsPC"
            }
            Return options
        End Function

        Public Function SetTextAsync(target As String, value As String, cancellationToken As CancellationToken) As Task Implements IUiActionDriver.SetTextAsync
            cancellationToken.ThrowIfCancellationRequested()
            Dim element = FindByAutomationId(target)
            element.Clear()
            element.SendKeys(value)
            Return Task.CompletedTask
        End Function

        Public Function ClickAsync(target As String, cancellationToken As CancellationToken) As Task Implements IUiActionDriver.ClickAsync
            cancellationToken.ThrowIfCancellationRequested()
            FindByAutomationId(target).Click()
            Return Task.CompletedTask
        End Function

        Public Function ReadTextAsync(target As String, cancellationToken As CancellationToken) As Task(Of String) Implements IUiActionDriver.ReadTextAsync
            cancellationToken.ThrowIfCancellationRequested()
            Return Task.FromResult(FindByAutomationId(target).Text)
        End Function

        Private Function FindByAutomationId(target As String) As IWebElement
            Return _driver.FindElement(MobileBy.AccessibilityId(target))
        End Function

        Public Sub Dispose() Implements IDisposable.Dispose
            _driver.Dispose()
        End Sub
    End Class
End Namespace
