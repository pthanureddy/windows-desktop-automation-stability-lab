# UI automation and API-level alternatives

## Decision matrix

| Approach | Strengths | Risks | Best use |
| --- | --- | --- | --- |
| Appium + WinAppDriver | Exercises the real Windows UI; readable AutomationId selectors; fits existing WebDriver skills | Slower; interactive desktop dependency; WinAppDriver server maintenance risk | A small number of end-to-end workflows and UI contracts |
| Direct Windows UI Automation | More direct Windows control access and fewer protocol layers | Windows-specific library code; still sensitive to UI tree changes | Focused component automation and diagnostics |
| ActiveX/COM or product API | Fast, deterministic, and independent of visual layout | Requires a supported automation interface; may miss UI integration defects | Broad functional coverage of legacy engineering operations |
| In-process unit/component tests | Fastest feedback and easiest fault isolation | Does not validate installed application or desktop integration | Algorithms, command handlers, persistence, and failure paths |

## Recommendation

Use a test pyramid. Put most functional cases below the UI through a supported product or automation API where one exists, retain focused Appium scenarios for high-value user workflows, and keep unit/component tests as the CI foundation. Before adopting ActiveX/COM, inventory the exposed object model, threading model, error contracts, version compatibility, and security boundaries. Run the same business scenario through both channels to compare runtime, flake rate, diagnostics, and maintenance cost.

This repository evaluates the trade-off but does not claim an ActiveX implementation because no product object model is available.

