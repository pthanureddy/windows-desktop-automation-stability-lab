# Architecture

This lab separates test intent from Windows UI technology so failures can be isolated and alternative automation channels can be evaluated without rewriting scenarios.

~~~text
JSON test commands
        |
        v
CommandExecutor ----> FailureClassifier ----> JSON / Markdown reports
        |
        v
IUiActionDriver
   |                         |
   v                         v
AppiumWindowsDriver      SimulatedEngineeringToolDriver
   |                         |
   v                         v
WinAppDriver / Windows UI    deterministic CI execution
        |
        v
WPF sample engineering tool (stable AutomationId selectors)
~~~

## Stability rules

1. Scenarios use semantic commands (SetText, Click, AssertText, VerifyFile) instead of raw element calls.
2. The action driver resolves controls by stable Windows AutomationId values.
3. Only transient timeouts and stale-element failures receive a bounded retry.
4. Missing controls, assertion mismatches, and artifact failures stop immediately because another attempt would hide a deterministic defect.
5. Every step records attempt count, duration, failure category, and diagnostic text.

The Appium adapter is intentionally thin. That keeps WinAppDriver-specific code at the boundary and lets the command layer remain testable without a desktop session.

