# Windows Desktop Automation Stability Lab

A test-engineering lab for a small Windows engineering tool. It demonstrates how to keep UI automation useful when desktop state is slow or inconsistent: semantic VB.NET commands, a thin Appium/WinAppDriver adapter, stable WPF AutomationIds, bounded retries, deterministic artifact checks, failure-pattern reports, and a Windows CI quality gate.

## What is implemented

- C# / .NET 8 WPF sample application that writes an engineering output file.
- VB.NET command-to-UI-action library with SetText, Click, AssertText, and VerifyFile commands.
- Appium Windows driver adapter using AutomationId selectors.
- Six failure categories with retries restricted to transient timeout and stale-element cases.
- Deterministic driver for repeatable CI without an interactive desktop.
- Ten automated tests covering retry policy, deterministic failures, artifact content, JSON loading, reporting, and Windows capabilities.
- Five-step sample functional scenario that creates and verifies an output artifact.
- Windows GitHub Actions workflow for restore, build, test, scenario execution, and diagnostic upload.

## Verified baseline

Verified on Windows with .NET 8 on 2026-07-16:

- release build: 0 warnings and 0 errors;
- automated tests: 10 passed, 0 failed;
- deterministic functional scenario: 5 of 5 steps passed;
- generated output content and the JSON/Markdown reports were checked after execution.

The measured sample is in reports/verified-run.

## Run locally

Requirements: Windows and .NET 8 SDK.

~~~powershell
dotnet restore WindowsDesktopAutomationStabilityLab.sln
dotnet build WindowsDesktopAutomationStabilityLab.sln --configuration Release
dotnet test WindowsDesktopAutomationStabilityLab.sln --configuration Release
dotnet run --project src/EngineeringTool.Runner/EngineeringTool.Runner.vbproj -- examples/stable-file-generation.json artifacts
~~~

To view the sample desktop application:

~~~powershell
dotnet run --project src/EngineeringTool.SampleApp/EngineeringTool.SampleApp.csproj
~~~

## Real Windows UI execution

AppiumWindowsDriverAdapter is production-shaped code and compiles against Appium.WebDriver, but this repository's quality gate does not start an interactive WinAppDriver session. A live run requires an Appium server with a compatible Windows driver, an interactive Windows desktop, developer-mode permissions where required, and the built application path. Keeping that dependency outside the deterministic gate makes the reliability boundary explicit.

## Engineering rationale

See:

- docs/architecture.md for the command-to-driver flow;
- docs/test-strategy.md for the failure taxonomy and diagnostic plan;
- docs/framework-evaluation.md for Appium, Windows UI Automation, ActiveX/COM, and in-process test trade-offs.

## Scope and provenance

This is an independent portfolio project. It contains no ABB or CBA source code, proprietary test cases, product interfaces, or internal data. It does not claim MFC or ActiveX implementation experience. The sample WPF tool and automation architecture were created only to demonstrate transferable Windows test-engineering decisions.
