# Jumbee-native UI + animated viewport (#128)

Tracking: [#128](https://github.com/JohnLudlow/GameEngineAdapter/issues/128), native child of #49.
Future realtime 4X direction #130 is context only; this trial does not implement that game.

Runnable throwaway V1–V6 comparison, not full conformance. Existing `jumbee.console` graphics sample stays unchanged.
Normal demo is left running in no-focus Herdr tab **Jumbee native UI #128 — ready** (`wB:tG`, pane `wB:pJ`).
Canonical `UiModel` and `HeadlessSelfCheck` are copied byte-for-byte from sibling `terminal.gui`:
[equality + hashes](evidence/canonical-copy-sha256.txt).

![demo gif](./docs/jumbee-console-native-ui-demo.gif)

## Run (from this directory)

```sh
dotnet restore TerminalRunner --locked-mode
dotnet run --project TerminalRunner -c Release
dotnet run --project TerminalRunner -c Release -- --smoke
dotnet run --project HeadlessSelfCheck -c Release
```

SDK **10.0.405**, exact Jumbee.Console **0.2.1**, transitive NTokenizers **6.1.1** locked.
Use a terminal at least **116 columns × 36 rows**. Layout is fixed, not responsive.

Normal mode persists until Q / Ctrl+Q. `--smoke` is explicit bounded scripted automation, not normal mode.
Native controls on the left, animated Canvas on the right, one Jumbee UI/session/input/frame owner.
No SharpConsoleUI or second terminal-output loop. Animated viewport is legitimate sibling composition,
not an assertion that arbitrary transparent HUD overlays are supported.

## Controls and expected behavior

Tab / Shift+Tab traverse canonical focus order via explicit adapter glue; Enter/Space activate native controls.
List arrows select; tabs have native headers. The default composite does not supply cross-group Tab traversal.
A action, S next list item, T checkbox, P programmatic Mixed then Checked, C content change,
B switch tab, M modal, N non-modal side, Escape close panel, H/J/K/L logical scrolling, Q quit.
Native checkbox is binary: Mixed is model state with an explicit label, not a native third state.
J/K scroll the native vertical frame. H/L change only the model's horizontal scroll value: native horizontal
viewport mapping is **unsupported in this prototype**. Closed side controls remain visible but their action is blocked.
Escape closes modal first, otherwise closes side; Q exits even with a modal open.

## Read order

`UiModel/` is the unchanged canonical state/event model. `TerminalRunner/Program.cs` owns startup/options;
`DemoScreen.cs` maps controls to model; `GameViewport.cs` draws shapes on the UI dispatcher;
`ScenarioAutomation.cs` owns opt-in bounded automation. `HeadlessSelfCheck/` validates only canonical model logic.

## Evidence and limits

See [EVIDENCE](EVIDENCE.md) and [FINDINGS](FINDINGS.md). Local captures are terminal text/ANSI unless
explicitly identified as actual media. No screenshots/video are fabricated. User may record video/GIFs.
Performance hooks report glue and library telemetry only; Herdr root-cause analysis is out of scope.

## Validation and review boundaries

Release build passed with zero warnings/errors; copied model suite: **18 pass / 0 fail / 9 not run**.
Native terminal observations include list/checkbox input, modal block/close, content changes, bottom scroll target,
animated viewport and shell reuse. `--smoke` ran and exited; it scripts adapter/model calls, not native input assertions.
LSP reported unresolved package references and a syntax diagnostic inconsistent with the successful compiler build;
no LSP-clean claim is made. Read EVIDENCE for details and superseded startup captures.

This layout can help judge a management/sidebar UI next to gameplay. It does not prove a transparent in-game HUD,
realtime simulation, high-load performance, resize behavior, native tri-state or complete mouse/focus conformance.
No #130 gameplay, 3D or combined-stack implementation is included.
