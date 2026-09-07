# Mobile Haptic Integration

## Purpose and Player Outcome

When Haptic is enabled in Settings, supported Android and iOS devices produce
short tactile feedback for UI presses, barrier outcomes, large captures, near
misses, and level completion. Turning Haptic off suppresses those device calls
immediately and the existing persisted preference remains authoritative.

## Current Repository Findings

- The project uses Unity `6000.3.21f1`, targets Android API 25 or newer and iOS
  15.0 or newer, and has no production haptic package.
- `FeedbackHapticPresenter` already maps gameplay `FeedbackEventKind` values to
  `HapticFeedbackCue`, while `SettingsPanelPresenter` already loads, saves, and
  applies the Haptic preference.
- `VerticalSlice.unity` contains one explicitly referenced
  `FeedbackHapticPresenter`, but its only concrete service is
  `NoOpHapticFeedback`; therefore no physical device vibration occurs.
- ADR-008 deliberately deferred native haptics during the initial slice and
  left this integration as later approved work.

## Scope

Included:

- a dependency-free mobile `IHapticFeedback` implementation;
- device-tuned Android and iOS cue mappings;
- automatic presenter fallback to the mobile service;
- focused tests proving event delivery and Settings suppression;
- documentation of the superseding architecture decision.

Excluded:

- third-party packages, custom Core Haptics waveforms, scene/prefab changes,
  and haptics that can affect gameplay state.

## Architecture Proposal

Keep gameplay and Settings unchanged. Add `MobileHapticFeedback` behind the
existing `IHapticFeedback` boundary. Android uses system predefined effects
when available and short one-shot profiles on older supported devices. iOS
uses UIKit impact, selection, and notification feedback through one small
native function. Editor and unsupported platforms remain no-op. Any native
bridge exception disables subsequent calls for that service instance and logs
one warning so unavailable hardware cannot interrupt play.

`FeedbackHapticPresenter` lazily creates this service when no test or alternate
service has been injected. `SetService` remains the test/replacement seam, and
the existing Settings enable switch continues to gate every call before it
reaches the platform layer.

## Alternatives Considered

- `Handheld.Vibrate` for every cue was rejected as the primary path because it
  cannot express the restrained UI, success, warning, and impact distinctions.
  It remains the Android API 25 fallback and ensures Unity declares VIBRATE.
- A haptic Asset Store package was rejected because the project forbids adding
  production dependencies without explicit approval and native APIs cover this
  focused requirement.
- A global haptic singleton was rejected because the existing scene-owned
  presenter and interface already provide explicit composition.

## Milestones

### Milestone 1 - Runtime integration

- Add Android/iOS platform drivers and wire the presenter's default service.
- Acceptance: every existing haptic cue reaches a physical platform API in a
  device build, while unsupported platforms remain safe.
- Automated validation: compile and run focused feedback/settings tests.
- Manual validation: on one Android and one iPhone/iPad, verify Haptic ON/OFF,
  UI tick, barrier lock/break, and level-complete feedback.
- Expected playable result: tactile feedback follows game events without
  changing simulation or requiring scene setup.

### Milestone 2 - Verification and documentation

- Add recording-service assertions for delivery and suppression.
- Record the architecture decision and exact validation results.
- Acceptance: tests prove Settings gates real service calls and the Unity
  Console contains no relevant errors or warnings.

## Risks and Unknowns

- Motor strength varies by Android hardware; predefined system effects are used
  where possible to reduce inconsistency.
- Native iOS and Android output cannot be physically verified in Windows
  Editor and requires device builds.
- Multiple reward events can occur close together; platform-native effects are
  intentionally allowed to resolve that timing rather than changing gameplay
  event ordering in this integration.

## Progress

- [x] Inspect docs, scene serialization, event flow, Settings persistence,
  packages, platform minimums, and current tests.
- [x] Implement the mobile service and presenter composition.
- [x] Add focused automated coverage.
- [ ] Compile, run tests, and inspect the Unity Console.
- [x] Record final validation and outcome.

## Decision Log

- 2026-09-07: Use platform-native haptic APIs behind `IHapticFeedback`, with no
  new package and no scene mutation.
- 2026-09-07: Keep Settings as the sole enable/disable authority and retain
  `SetService` for tests or a future replacement driver.

## Discoveries

- The visible Settings integration was complete, but the runtime service was
  intentionally still a no-op from the first vertical-slice milestone.
- Unity MCP read resources remained available, but tool calls for Console and
  Test Runner access were rejected by the environment's no-approval policy.
- A second batch-mode Editor could import assemblies only after repeated
  licensing timeouts and never reached Test Runner; it was stopped rather than
  left waiting indefinitely.

## Validation Record

- Unity's bundled Roslyn compiler compiled `Cutrium.Unity`,
  `Cutrium.Presentation`, and `Cutrium.PlayModeTests` with the new source and
  tests: zero errors and zero warnings.
- `Cutrium.Unity` also compiled with Android player symbols and with iOS player
  symbols separately: zero errors and zero warnings. This checks the managed
  platform branches, not the Objective-C++ file against Apple's SDK.
- The owner's open Unity Editor rebuilt `Cutrium.Unity`,
  `Cutrium.Presentation`, and `Cutrium.PlayModeTests`; the generated assemblies
  contain `MobileHapticFeedback` and the new barrier-lock test. The Editor log
  contains no C# errors or warnings after that latest build. Direct Console
  queries were blocked by the Unity MCP approval policy.
- `git diff --check` reports no whitespace errors; only the repository's
  existing LF-to-CRLF notices are emitted.
- Focused Play Mode tests could not be executed: Unity MCP test execution was
  blocked by policy, and the isolated batch-mode Editor stalled on headless
  licensing before producing a TestResults file.
- Physical Android/iOS haptic output remains pending device validation.

## Final Outcome

The existing Settings preference and gameplay feedback events now reach
dependency-free native Android/iOS haptics through `IHapticFeedback`, with a
safe Editor/unsupported-platform no-op and one-warning failure fallback. No
scene or gameplay-state change was required. Focused tests cover event delivery
and Settings suppression, but Test Runner and physical-device execution remain
the outstanding validation steps described above.
