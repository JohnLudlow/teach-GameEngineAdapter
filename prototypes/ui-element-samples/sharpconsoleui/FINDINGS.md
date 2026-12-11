# Findings: native controls reduce glue, not the model adapter

SharpConsoleUI 2.11.1 gives this representative demo a native scroll panel, checkbox, list,
tabs, progress bars and modal/non-modal windows. It runs successfully in Herdr on Windows.
This is not acceptance: the prototype stops short of a complete native/model focus and scroll adapter.

## Comparison with Terminal.Gui #60

| Pain point | SharpConsoleUI evidence | Conclusion |
| --- | --- | --- |
| Flat Tab order across groups | Tab reached CheckboxControl, ButtonControl then ListControl inside the panel. No remapping was used. Full cross-group cycle not verified. | Local native traversal works; flat order across all groups remains not run. |
| Wheel scrolling | Raw SGR wheel-down at (80,20) changed native Y from 4 to 5; no custom wheel handler. | Native wheel is a strength. Horizontal wheel not run. |
| List edge focus hand-off | Initial down-key replay happened on a ButtonControl, then later on the panel after a pointer click. It scrolled the panel, not the selection. | Incorrect test target; list-edge verdict not run, not pass. |
| Mouse-click focus stability | Raw SGR click at (54,22) left the app running and moved native focus to ScrollablePanelControl. It did not select Beta. | One click was stable; #60's list-click/Beta sequence not reproduced. Not a proof that the exception cannot occur. |

Terminal.Gui recorded 27 transitive packages. This graph has 14, but includes HTML/CSS,
Markdown, image/font and TextMate dependencies. Smaller count is not the same as a simpler risk profile.
SharpConsoleUI's main package is MIT. StbImageWriteSharp 1.16.7 publishes no license declaration in
its nuspec and no license file in its nupkg; that is an unresolved preflight gap, not a permissive-license claim.

## Integration costs and limitations

- Runner glue maps native callbacks to unchanged UiClient; `_syncing` suppresses feedback.
  The readability refactor separates DemoControls composition from DemoApplication callbacks/synchronization.
  Native types stay entirely in TerminalRunner.
- The runner does not force native focus from model state. This avoids the specific #60 forced-focus strategy,
  but native Tab focus and model focus diverge. Complete V4 focus preservation is therefore not proven.
- Native horizontal scrolling requires `HorizontalScrollMode = ScrollMode.Scroll`, not the default wrapping,
  plus deliberately oversized content. Scrolling the panel shifts the entire form horizontally, including labels.
- Native offsets use measured layout. The model uses a fixed 54×14 viewport and 90×32 content.
  Offsets are displayed separately; wheel and H/J/K/L do not emit model Scroll notifications.
- CheckboxControl exposes boolean Checked, not Mixed. F5 retains Mixed in the model and in the label/event;
  the checkbox itself is unchecked. Full native tri-state equivalence fails.
- List content changes clear/refill native items with a synchronization guard and restore selected index.
  Tabs remain the same native object. Selection/tab state preservation beyond the initial state was not verified.
- Modal/non-modal windows use WindowBuilder and native window management, not a nested runner.
  Close invokes model Restore, but native focus restoration is independently managed and can scroll the panel.
  A modal-close capture changed native scroll Y from 3 to 1.
- Timers enqueue UI changes through EnqueueOnUIThread. Idle text/progress updates continue without input;
  last non-idle event is retained. Native indeterminate animation was not separately measured.
- First build failed on API assumptions (non-IDisposable system, OnClosed rather than Closed,
  required RequestExit exitCode). These were corrected without dependency changes; both logs remain.
- Some reads preceded a repaint despite delays. Captures are snapshots, not atomic action/assertion pairs.
  Terminal scroll/focus lines are more useful than attributing each snapshot to its immediate command.

## User review observation

The user reports excellent responsiveness/stability and fewer observed issues than Terminal.Gui.
This is human feedback from using the prototype, not an automated comparison or proof of full V1–V6 conformance.
Native interactions were not rerun after the behavior-preserving readability refactor.

## Handoff

For #116: decide measured viewport/layout versus fixed model bounds; native scroll cannot silently replace model scroll.
For #117: complete focus observation/recovery and boolean-versus-tri-state mapping before claiming contract equivalence.
For #118: compare native wheel/window support against incomplete model synchronization and dependency-license gap.
No GitHub comments were posted, per the user's instruction. Stop here for user feedback rather than extending
this throwaway into a production adapter.
