# Findings

## Research question result

Provisional Terminal.Gui 2.6.0 supported the accepted V1-V6 interactions in this bounded, disposable prototype through
an engine-neutral model. Real-terminal captures covered composition, nested layout, horizontal and vertical scrolling,
modal blocking, non-modal access, focus restoration, state preservation, event origins, idle progress, normal exit and
shell reuse. Deterministic headless checks drove the same `UiModel` logic and added explicit focus-recovery cases that
were not observed natively.

This is not final library acceptance. Issue #118 owns comparison and final selection, and this prototype only evaluated
Terminal.Gui 2.6.0. It also does not clear production delivery gates, prove backend substitution, settle mouse scope, or
implement #119-#125 investigations.

## What worked

- The engine-neutral split held. `UiModel` has no Terminal.Gui reference, and the headless project resolved no packages.
  Terminal.Gui types stayed in `TerminalRunner`.
- The eight agreed controls were represented and visible. Terminal.Gui 2.6.0 uses `Terminal.Gui.Views.Tabs` rather than
  an older `TabView`; `Tabs` rendered selectable Alpha and Beta pages and selected a page by setting `Value`.
- Scrolling needed explicit `SetContentSize`, `ContentSizeTracksViewport = false` and
  `ViewportSettingsFlags.HasScrollBars`. With that glue, content beyond the panel viewport was reachable in both
  directions and the scrollbar thumb moved.
- Modal behaviour was real: a nested `Application.Run(dialog)` blocked the underlying UI, and closing it restored the
  model's saved focus. Non-modal side-panel focus was permitted and closing restored prior focus.
- Same-control content changes preserved focus, tab, selection and scroll in the model and in the visible header state.
  The list source needed an explicit refresh to apply changed text.
- User and programmatic notifications were distinguishable in both paths. The checkbox Mixed to Checked programmatic
  activation was visible as `[Programmatic] Check ... Mixed->Checked - Activation`.
- Determinate and indeterminate progress advanced with no user input through `Application.AddTimeout`, and normal exit
  returned the shell to a usable prompt.

## Integration costs

1. A custom adapter layer was necessary. Terminal.Gui events were mapped into `UiClient` calls with `EventOrigin.User`;
   timer-driven changes used `EventOrigin.Programmatic`. A `_syncing` guard prevented feedback loops when model state
   was pushed back into controls.
2. `ListView` required an `ObservableCollection<string>` installed with `SetSource`. Content replacement had to clear
   and refill that collection and then restore `SelectedItem`, otherwise selection state would have been lost.
3. `Tabs` selection is focus-driven and its `Value` is a `View`. The adapter had to map logical tab IDs to views and
   suppress focus events while syncing.
4. Scrolling was not automatic from oversized subviews. The model clamped scroll values against explicit content and
   viewport dimensions, then the runner applied the returned delta with `ScrollHorizontal` and `ScrollVertical`.
5. Modal handling required nested `Application.Run`. The model had to keep the underlying focus saved while native focus
   moved into the dialog; close logic explicitly restored, fell back or emptied focus.
6. The one-second idle timer was useful evidence but overwrote the visible "last event" line. A production UI would need
   a persistent event area or less frequent status redraws.
7. A prototype-local `global.json` was needed because the global SDK default was 11.0.100 and the requested stack was
   .NET 10. Installed 10.0.404 was pinned without installing anything.
8. Terminal.Gui 2.6.0 resolved 27 transitive NuGet packages, including Microsoft.Extensions 11.0.0 and TestableIO
   abstractions. All were permissive, but the dependency graph is not trivial for a UI candidate.

## Limitations and negative results

- The first headless run failed one check because its expectation wrongly required focus to remain on an underlying
  control while a modal was open. The model correctly moved focus within the modal. The expectation was corrected; both
  logs are retained.
- The first terminal pane was only 42 columns wide. Terminal.Gui warned that `ListView` was temporarily disabled because
  the window was narrower than 50 columns. That pane was closed and a wider pane was used.
- The terminal layout later changed externally to a much wider viewport, which made the original content fit and
  invalidated the scrolling demonstration. The final app used a fixed 78 by 38 window. This restored the scroll
  scenario, but the modal dialog centred on the larger terminal and left remnants outside the fixed app frame after
  closing.
- The custom "Blocked attempts" label in the modal did not render visibly. Blocking was still visible through the
  last-event line and model status. This is a concrete glue/redraw gap to investigate if modality is adopted.
- Non-modal side-button activation was sent repeatedly, but the one-second idle timer overwrote the activation event
  before capture. Non-modal focus and lack of Blocked events were observed; the explicit activation event is
  headless-only evidence.
- Alternate-screen output did not enter host scrollback. The `TERMINAL_EXIT_CLEAN` marker was not visible after exit, so
  shell usability was verified separately with a command in the same Herdr pane.
- Headless checks do not establish terminal appearance, native focus or shell cleanup. Terminal captures do not provide
  deterministic assertions for every branch. The two evidence classes must not be merged.
- Mouse scope, key lifetime and repeat semantics, resize/redraw behaviour under production load, backend substitution
  and full UI conformance were out of scope.

## User review follow-up

See [USER-REVIEW-ISSUES.md](USER-REVIEW-ISSUES.md) for the detailed evidence, source citations and classifications, and
[MOUSE-REPLAY.md](MOUSE-REPLAY.md) plus `evidence/mouse-replay-debug.log` for the direct pointer replay.

- Mouse wheel scroll: prototype glue choice. `HasScrollBars` was set, but no wheel binding or `MouseEvent` handler
  called `UiClient.ScrollBy`; Terminal.Gui leaves wheel events unbound by default.
- Checkbox/button overlap: prototype layout choice. Fixed X positions ignored Button auto width and interior padding;
  hover italics are theme styling and affect visibility, not geometry.
- Tab keyboard navigation: prototype glue choice using Terminal.Gui TabGroup semantics. `Tabs` uses F6 group navigation
  and arrow keys, while the model excludes tabs and idle sync forces focus back to tracked controls.
- Padding: prototype layout choice. `View.Padding`, `Button.NoPadding` and `Tabs.TabSpacing` exist; the sample did not
  use them.
- Click sequence exiting: reproduced by Herdr mouse replay. After list clicks, the Beta tab click produced an unhandled
  `FocusChanging was not cancelled and the HasFocus value did not change` exception in Terminal.Gui's
  `Arranger.HandleMousePressed` -> `View.SetFocus()` path while `SyncFromState` restored model focus. Quit was not
  activated; the exception ended the session.

Policy: bind wheel and group navigation explicitly in the adapter, use layout primitives and padding, represent tab
focus or suppress it, avoid forcing native focus from model synchronization during mouse focus events, and keep quit out
of generic activation and fallback-focus paths.

## Revision 2 fixes

See [revision-2 results](evidence/revision-2/RESULTS.md) and [MOUSE-REPLAY.md](MOUSE-REPLAY.md#revision-2-replay). The
wheel adapter maps wheel flags to `UiClient.ScrollBy`; vertical wheel down and up were replayed successfully, while
horizontal wheel encoding remains unverified in this Herdr host. Sibling X positions are now computed from control
rights, `Tabs.TabSpacing` is 2, and italic hover styling is disabled on shown controls. Tabs are focusable in the model,
`Tabs.ValueChanged` updates focus and tab state, and forced focus skips tab IDs and catches `InvalidOperationException`.
The original exception evidence is preserved. The help text is split and the event line filters idle/progress events, so
`P mixed->checked` stays visible. These are prototype fixes, not final-library acceptance.

## Revisions 3 and 4

Revision 3 (evidence under `evidence/revision-3/`) made the programmatic Mixed to Checked change a visible two-step
transition, fixed dialog remnants after closing the modal by positioning the dialog, and added a headless check that the
modal blocks tab selection. Revision 4 (see [USER-REVIEW-ISSUES.md](USER-REVIEW-ISSUES.md)) found that native focus
never reached the form controls because their container was not focusable, that `Tab` cycles within a group while `F6`
moves between groups, and that Terminal.Gui 2.6.0 buttons raise `Accepted` rather than `Activated`. Those are further
integration costs for the glue list above. Revision 4 has no committed terminal captures, and the committed source sets
`Tabs.TabSpacing = 0`, which differs from the revision-2 description; see
[EVIDENCE.md](EVIDENCE.md#currency-of-the-evidence).

## Open questions for owners

- **#116 layout/contracts**: confirm that `Tabs` is an acceptable representation of the agreed tabs control and decide
  how oversized content and viewport dimensions should be expressed in an engine-neutral contract.
- **#117 state/events/lifecycle**: decide the precise modal focus contract for fallback and empty cases, whether Mixed
  is a first-class activation state, and how a client should distinguish user from programmatic notifications without
  leaking framework event types.
- **#118 candidate selection**: compare this evidence with the alternative candidate prototype. Treat the fixed-size and
  dialog-centring artifacts, transitive dependency count and custom glue as evaluation inputs. Also record three
  user-reviewed findings: `Tab` cycles within a group and `F6` moves between groups, so a flat `Tab` order across groups
  needs adapter remapping; `Up`/`Down` at the edges of a `ListView` hand focus to a neighbouring control; and mouse
  wheel scrolling needed an adapter, with horizontal wheel encoding unverified. Do not treat this prototype as
  acceptance.

## Disposition

The code is throwaway and should not be merged into production. Retain the reproducible scenarios, source snapshot,
README, evidence captures and this findings document under `prototypes/ui-element-samples/terminal.gui/` on branch
`prototype/60/tui-elements` for the named owners. The branch was pushed and pull request #3 opened by the user; nothing
has been merged or deleted.
