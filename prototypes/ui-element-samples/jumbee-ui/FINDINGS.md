# Findings: Jumbee-native UI (#128)

## Result

A visible, persistent Jumbee 0.2.1 UI runs alongside an animated native Canvas, with one terminal/session,
input dispatcher and frame compositor. This corrects the earlier sample's graphics-only presentation:
Jumbee has real interactive widgets, not merely drawing primitives.

This is a candidate for an in-game management/sidebar UI, not acceptance for the #130 realtime 4X game.
The viewport is a sibling of the controls, not a transparent full-screen HUD. Pause/speed controls, game
simulation, input capture under game load, 3D and final backend selection remain outside this trial.
No SharpConsoleUI composition or second render/output loop was added.

## Same scenario, unchanged model

`UiModel` and `HeadlessSelfCheck` are byte-identical copies of the existing Terminal.Gui prototype;
`evidence/canonical-copy-sha256.txt` records per-file hashes and equality checks. `UiClient` values and event
semantics were not forked to make the package look compatible. Package types stay in `TerminalRunner`.
The model checks returned **18 pass / 0 fail / 9 not run**; they do not prove native widget behavior.

| Scenario | Native implementation / adapter glue | Observed result and gap |
| --- | --- | --- |
| V1 composition / eight controls | Button, TextLabel, ListBox, Checkbox, ControlFrame, CompositeControl/Grid group, TabPanel, ProgressBar | Visible beside Canvas. Group is composition glue, not a distinct GroupBox. |
| V2 nested layout / scrolling | Native Grid nesting, ScrollableGroup `IScrollable.MeasureHeight`, ControlFrame.Scroll | Vertical target reached. H/L update canonical horizontal state only: **no native horizontal viewport mapping**. Native and canonical viewport extents are not pixel-identical. |
| V3 focus / activation / selection / check / tabs | Native activation/selection/toggle/header events; guard against sync feedback; canonical Tab traversal explicitly mapped | Down changed Alpha→Beta; Space changed checkbox; Enter activated Action. Cross-group Tab is adapter glue (composite default does not traverse children). Mixed is a label on a binary Checkbox, not native tri-state. |
| V4 modal / non-modal / focus recovery | Native Dialog overlay plus model panel state; native side controls in a persistent reserved region | Modal opened, blocked underlying A shortcut, restored saved tabBeta model focus on Escape. Side state opened while main stayed usable. Closed side region remains visible and action is blocked by adapter; it is not dynamically removed. Fallback/empty native recovery not exercised. |
| V5 content / state / event origin | Same widgets updated from model under a syncing guard; persistent event line excludes idle/progress | Status/list text changed with selection retained. User and programmatic model events recorded. UI mouse/wheel state preservation not exhaustively replayed; native wheel scroll does not update canonical scroll state in this prototype. |
| V6 idle progress / exit | Native progress + spinner, Canvas.Feed dispatcher tick, UI.Stop | Idle tick and viewport advance without input; normal exit returned usable shell. Timings are instrumentation, not a benchmark or root-cause diagnosis. |

## Native-source provenance

Package 0.2.1 repository commit: `2a8ed4c67177771855fa4314036e6d7adb91b49b`.
Relevant pinned source copies are `evidence/source/*.cs.txt` (extension prevents accidental compilation):
Grid, Boundary, TabPanel, ToggleButton, Dialog, IFocusable, CompositeControl and ProgressBar.
The earlier graphics sample's pinned package/API investigation is reused; package graph, licence declarations
and notices are copied locally with provenance in EVIDENCE. No dependency substitutions.

`CompositeControl.TabNavigatesChildren` defaults false. The prototype explicitly maps canonical Tab/Shift+Tab
instead of pretending native traversal matches the shared scenario. `ToggleButton.IsChecked` is boolean, so
native Mixed was not claimed. `Dialog.Show` uses Jumbee's own modal overlay; Canvas uses its own Feed on the
same UI dispatcher. Neither the viewport nor model writes terminal bytes directly.

## Performance and suitability

Final observed normal-session exit: **463 Canvas frames**, **0.120 ms mean viewport glue**, library final
**5.760 ms average write**, **17.020 ms average latency** (`evidence/final-exit.txt`). Nominal viewport tick is
200 ms, not a guaranteed frame rate; idle model tick is every five callbacks, not elapsed-time simulation.
The smoke session had different timings (0.470 / 28.586 / 94.883 ms) and is retained separately.
These are tiny-scene, mixed-state rolling measurements; not comparable to the old filled-polygon workload.

User previously reported several seconds/frame in Herdr and much faster rendering outside. That observation
is attributed, not independently reproduced here, and no library regression or Herdr/root cause is inferred.
More hooks already available: `UI.AverageDrawTime`, `AverageWriteWaitTime`, `WriteQueueDepth`, `AverageFrameLatency`;
the sample displays viewport glue/write/latency and prints counters at exit. Separate investigation owns root cause.

The native controls seem useful for a management/tooling-like side panel next to a game viewport, but this
trial cannot establish game suitability under load. Terminal cell limits, fixed layout, focus routing,
Unicode/glyph limits, partial conformance and mouse/state gaps still need decisions and tests.

## Remaining limits

No actual screenshot/video/GIF was produced; local evidence is searchable terminal text/ANSI and logs.
No transparent HUD, full-screen game background, resize adaptation, actual 4X simulation, 3D, mouse replay,
full horizontal scrolling, native tri-state, fallback/empty focus recovery or complete V1–V6 certification.
Native viewport geometry has real-terminal observations, not a standalone headless geometry assertion suite.
An LSP probe reported unresolved Jumbee references and a syntax diagnostic inconsistent with the successful
SDK build; diagnostics are not claimed clean and tooling diagnosis is deferred.
