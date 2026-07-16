# Test strategy and failure analysis

## Scope

The test suite covers command translation, action execution, retry decisions, artifact verification, report generation, and Windows/Appium capability configuration. The sample scenario generates and validates a file through the same command interface used by the desktop adapter.

## Failure taxonomy

| Category | Typical signal | Retry? | Response |
| --- | --- | --- | --- |
| Transient timeout | UI is present but not ready | Yes, bounded | Retry and record attempts |
| Stale element | UI tree changed during action | Yes, bounded | Re-resolve selector and retry |
| Element not found | Invalid or changed AutomationId | No | Update UI contract or application |
| Assertion mismatch | Wrong visible state | No | Investigate product behavior |
| Artifact failure | File missing or wrong content | No | Investigate functional output |
| Driver failure | Session or protocol error | No by default | Capture server and environment diagnostics |

Retries are deliberately narrow. A blanket retry policy can turn deterministic regressions into intermittent green builds.

## Test layers

- Unit tests: deterministic checks for classification, retry limits, assertion diagnostics, JSON scenario loading, and reports.
- Component scenario: executes five user-level commands against a deterministic driver and verifies the generated file.
- Windows UI integration: the Appium adapter targets the WPF sample through AutomationIds. This layer requires an interactive Windows desktop and a compatible Appium/WinAppDriver server.
- CI quality gate: Windows runner restores, builds, executes all deterministic tests, runs the component scenario, and uploads the execution report.

## Diagnostics to add in a production system

- screenshot and page-source capture on UI failure;
- Appium/WinAppDriver logs and application logs correlated by test run ID;
- timing percentiles per action and selector;
- failure frequency grouped by application version and environment;
- quarantine only with an owner, expiry date, and tracked root-cause issue.

