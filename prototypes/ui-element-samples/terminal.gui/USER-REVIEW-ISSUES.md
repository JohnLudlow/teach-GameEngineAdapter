# User review issues

## Objective

Determine the cause and classification of five problems reported after review of the Terminal.Gui 2.6.0 prototype, using
the current prototype source and the Terminal.Gui 2.6.0 package docs and upstream source at the package commit. This is
documentation only. No source code, experiment run, issue comment or issue state was changed.

## Evidence provenance

Prototype line references are relative to `prototypes/ui-element-samples/terminal.gui/`.

Terminal.Gui line references are to upstream source at commit `5cc059119ba9d2c8d8d8db3bb2f7980d7cea6118`, the commit
recorded in the `Terminal.Gui 2.6.0` nuspec. The source files used were `Terminal.Gui/ViewBase/Mouse/View.Mouse.cs`,
`Terminal.Gui/ViewBase/View.Navigation.cs`, `Terminal.Gui/ViewBase/View.Command.cs`,
`Terminal.Gui/ViewBase/Adornment/TitleView.cs`, `Terminal.Gui/Views/Tabs.cs`, `Terminal.Gui/Views/Button.cs`,
`Terminal.Gui/Views/CheckBox.cs`, `Terminal.Gui/App/Application.cs`, `Terminal.Gui/App/Keyboard/ApplicationKeyboard.cs`
and `Terminal.Gui/Drawing/Scheme.cs`. Package XML documentation line references are to `Terminal.Gui.xml` in the
restored package.

Observed fact means the user reported it or it is visible in the retained captures. Inference means the source makes a
cause likely but no reproduction proved it. A later Herdr mouse replay did inject SGR wheel and click events; it is
recorded in [MOUSE-REPLAY.md](MOUSE-REPLAY.md) and `evidence/mouse-replay-debug.log`. Statements that remain inferred
are marked as such.

## Issue 1: Mouse wheel scroll does not work

Observed fact: the user reported that mouse wheel scrolling does not move the scrollable panel. The prototype evidence
showed scrolling only through `H/J/K/L` keys and scrollbar visuals. A later Herdr replay injected five wheel-down events
at `(20,15)`; the scroll line stayed at `scroll=0,0/36,18` while a control left-click at `(5,12)` did change selection,
confirming that pointer events reached the app.

Source fact: Terminal.Gui delivers wheel input to `View.NewMouseEvent`, which calls `RaiseCommandsBoundToWheelFlags`
only for `mouse.IsWheel` at `View.Mouse.cs:626`. `RaiseCommandsBoundToWheelFlags` at `View.Mouse.cs:991-1001` only calls
`InvokeCommandsBoundToMouse`, and `InvokeCommandsBoundToMouse` at `View.Mouse.cs:1022-1025` returns `null` when
`MouseBindings.TryGet` finds no binding. The XML docs state the same at `Terminal.Gui.xml:29990`: "By default, all mouse
wheel events are not bound." Reflection over `View.DefaultMouseBindings` found four bindings: Activate, Context,
StartSelection and StartRectangleSelection. No wheel flag was bound.

Source fact: the prototype sets `ViewportSettingsFlags.HasScrollBars` at `TerminalRunner/Program.cs:73-75`, but no
`MouseEvent` handler or `MouseBindings` assignment exists anywhere in `TerminalRunner/Program.cs`. Scrolling is invoked
only by the key switch at `TerminalRunner/Program.cs:385-400`, which calls `Scroll`, and by `Scroll` at
`TerminalRunner/Program.cs:433-447`, which calls `UiClient.ScrollBy`.

Cause: `HasScrollBars` supplies scrollbar visuals and flags; it does not bind wheel input. The prototype omitted the
adapter step that would translate wheel flags into the same `UiClient.ScrollBy` call used by the keyboard path. This is
not evidence that Terminal.Gui cannot scroll by wheel; the library exposes bindings and low-level mouse events.

Classification: prototype glue/layout choice, with Terminal.Gui default behaviour as the constraint.

Policy advice: bind `WheeledUp`, `WheeledDown`, `WheeledLeft` and `WheeledRight` to model scroll commands through
`MouseBindings`, or handle `MouseEvent` and call the same engine-neutral scroll API. Treat wheel input as another
view-to-model adapter, not as a side effect of scrollbar visibility. Verify it in a mouse-capable terminal before
claiming support.

Unknown: SGR wheel-down events were reproduced in this Herdr pane, but other terminals' wheel encoding and gesture
timing were not tested.

## Issue 2: Enabled checkbox and nearby label/button overlap when selected

Observed fact: the user reported overlap around the Enabled checkbox when selected, with italic hover making it worse.
Retained captures show the row `⟦ Action ⟧☐ Enabled     ⟦ Change content ⟧`, so Action and Enabled are adjacent with no
blank column between them.

Source fact: the prototype places Action at `X = 1`, Enabled at `X = 11` and Change content at `X = 25` using fixed
coordinates at `TerminalRunner/Program.cs:94-103`. It uses no `View.Padding`, `Margin`, `Button.NoPadding` or computed
sibling positions anywhere in `TerminalRunner/Program.cs`.

Source fact: `Button` sets `Width = Dim.Auto(DimAutoStyle.Text)` at `Button.cs:78-79`. Its default decoration is built
by `GetDecoratedText` at `Button.cs:347-354`, and `GetInteriorText` at `Button.cs:357-369` adds a leading and trailing
space unless `NoPadding` is set. Therefore `Action` naturally renders as `⟦ Action ⟧`, ten columns wide from X=1 through
X=10, leaving the checkbox at X=11 immediately adjacent. `CheckBox` also auto-sizes at `CheckBox.cs:34-35`, and
`UpdateTextFormatterText` at `CheckBox.cs:242-261` renders a one-column glyph plus a space plus the text. Checked and
unchecked glyphs are both one column (`CheckBox.cs:264-270`), so the source does not show a width increase when
selected.

Source fact: hover is a theme/hover behaviour. Mouse entry sets `MouseState.In` and requests redraw at
`View.Mouse.cs:160-165`; the default hover role is `Highlight` at `View.Mouse.cs:1062-1064`; and `Scheme.cs:420-431`
derives Highlight with `TextStyle.Italic`. Italic changes rendering style, not cell width. It can make adjacent controls
harder to distinguish, but it does not explain a geometry change.

Cause: the overlap is caused by fixed X guesses that do not account for Button's auto width, brackets and interior
padding. Hover italics can increase perceived crowding; they are not the geometric cause.

Classification: prototype glue/layout choice, with theme/hover behaviour affecting visibility.

Policy advice: use layout containers, computed sibling positions, `Pos.Align`, explicit `View.Padding`, `Margin` and
deliberate `Button.NoPadding`/`Tabs.TabSpacing` settings. Verify checked, focused and hovered states in the chosen
theme. Do not rely on glyph state or italics to create separation.

Unknown: the exact terminal rendering of italic and the precise visual severity were not measured in this follow-up;
only the user report and captured text row are available.

## Issue 3: Keyboard navigation cannot move between tabs and list/buttons

Observed fact: the user reported that keyboard navigation cannot move between the tab control below and the list/buttons
above. Earlier evidence showed a custom `B` key switched tabs and `Tab` moved native focus among tracked controls, but
no native focus trace across the tab group was captured.

Source fact: Terminal.Gui `Tabs` is a navigation group. Its constructor sets `CanFocus = true` and
`TabStop = TabBehavior.TabGroup` at `Tabs.cs:38-41`, binds arrow keys to Up/Down/Left/Right commands at `Tabs.cs:46-56`,
and marks tab subviews `CanFocus = true` with `TabStop = TabBehavior.TabStop` at `Tabs.cs:444-447`. `TitleView` is
focusable, excludes Enter, and binds LeftButtonClicked to `Command.HotKey`, which calls `SetFocus`, at
`TitleView.cs:29-62`. `Tabs.OnFocusedChanged` sets `Value` from the focused tab at `Tabs.cs:335-350`. Arrow commands
select or focus tabs at `Tabs.cs:663-681`, and `FocusContent` restores focus into the selected tab at `Tabs.cs:731-740`.

Source fact: the default `Tab` key moves `NextTabStop`, while `F6` moves `NextTabGroup` at `Application.cs:316-319`;
`ApplicationKeyboard.cs:233-239` maps those commands to `AdvanceFocus` with `TabBehavior.TabStop` or
`TabBehavior.TabGroup`. `View.Navigation.cs:1055-1060` documents the same defaults, and `View.Navigation.cs:58-107`
special-cases group navigation.

Source fact: the fake model excludes tabs from focus. `UiClient.IsFocusable` allows only Button, List and CheckBox at
`UiModel/UiClient.cs:79-80`, and `_focusOrder` at `UiModel/UiClient.cs:20-28` contains no tab or tab-page ID.
`TerminalRunner/Program.cs:242-254` wires `HasFocusChanged` only for six IDs, not the tabs. `SyncFromState` at
`TerminalRunner/Program.cs:293-298` forces native focus back to the model's focused view, and the one-second idle timer
at `TerminalRunner/Program.cs:17-22` calls it repeatedly.

Cause: Terminal.Gui expects group navigation through F6/TabGroup and arrow keys, while the prototype's engine-neutral
model has no tab focus concept and periodically overrides native focus with its limited focus set. The custom `B` key at
`TerminalRunner/Program.cs:401-407` bypasses native tab navigation instead of integrating it.

Classification: prototype glue/layout choice, with Terminal.Gui TabGroup behaviour as the library semantics that the
glue failed to model.

Policy advice: decide whether tabs are focus targets in the engine-neutral contract. If yes, add them to the focus order
and map `NextTabGroup`/`PreviousTabGroup` plus tab arrow commands into model calls. If no, keep tabs programmatic and
prevent native focus from entering them. In either case, do not let idle synchronisation silently overwrite native
focus.

Unknown: no key-by-key focus trace across the TabGroup was captured, so the exact native stopping point before the
forced sync is inferred from source rather than observed.

## Issue 4: Lack of padding makes controls hard to distinguish

Observed fact: the user reported that some controls are hard to distinguish because of missing padding. The
fixed-coordinate row in Issue 2 is the concrete prototype instance.

Source fact: Terminal.Gui provides padding. `Terminal.Gui.xml:30263-30274` describes `View.Padding` as an adornment
inside the view that offsets the viewport from the border and notes that changing adornment size triggers layout. Tabs
provide spacing through `Tabs.TabSpacing`, defaulting to `-1` to share one border edge at `Tabs.cs:107-126`. Button
provides interior padding by default at `Button.cs:357-369` and exposes `NoPadding` at `Button.cs:219`.

Source fact: the prototype sets none of these in `TerminalRunner/Program.cs`; it uses absolute X/Y placements and
default tab spacing.

Cause: this is a prototype layout choice, not a lack of library support. The library has padding and spacing APIs; the
sample did not use them.

Classification: prototype glue/layout choice.

Policy advice: use padding as an explicit layout decision. Prefer containers and computed positions over absolute X
guesses. Set `Tabs.TabSpacing` when adjacent headers need a gap. Check the result under focus, hover and checked states,
because theme styling can reduce apparent separation.

Unknown: no alternative padded layout was tested, so this document does not claim a specific padding value is
sufficient.

## Issue 5: Clicking Alpha, Beta, Gamma then the Beta tab exits immediately

Observed fact: the user reported that after clicking Alpha, Beta and Gamma in the list, clicking the Beta tab exits the
sample immediately. Herdr replay reproduced it: clicks at `(5,12)`, `(5,13)` and `(5,14)` left `sel=2:Gamma`,
`tab=tabAlpha` and `focus=listItems`; a click on the Beta tab at `(13,19)` exited immediately. A fresh app that clicked
only the Beta tab did not exit. See [MOUSE-REPLAY.md](MOUSE-REPLAY.md).

Source fact: the prototype has direct quit paths. The Exit button activation handler calls `_app.RequestStop(this)` at
`TerminalRunner/Program.cs:195-200`. The F10 key handler calls `HandleActivate("btnQuit")` and then
`_app.RequestStop(this)` at `TerminalRunner/Program.cs:368-371`. Terminal.Gui also binds `Command.Quit` to `Esc` by
default at `Application.cs:313`; the prototype intercepts Esc only while a non-modal side panel is open at
`TerminalRunner/Program.cs:381-384`.

Source fact: a click on a tab header should not directly invoke quit. `TitleView.cs:61-62` binds `LeftButtonClicked` to
`Command.HotKey`, and `TitleView.cs:40-51` handles HotKey by calling `SetFocus`. `Tabs.OnFocusedChanged` at
`Tabs.cs:335-350` sets `Value`, and `Tabs.ChangeValue` at `Tabs.cs:285-327` focuses the selected tab and raises
`ValueChanged`. The prototype's `ValueChanged` handler at `TerminalRunner/Program.cs:231-240` only calls
`_client.SelectTab` and `SyncFromState`. No call to `Activate("btnQuit")`, `RequestStop`, `Command.Quit` or
`DefaultAcceptView` appears in this path.

Source fact: the prototype does not mark Exit as a default accept target. Terminal.Gui redirects unhandled
`Command.Accept` only to an `IAcceptTarget` with `IsDefault = true` at `View.Command.cs:1294-1304` and
`View.Command.cs:1400-1425`. The Exit button at `TerminalRunner/Program.cs:139` only sets `Id`, `Text`, `X` and `Y`; no
`IsDefault` is set. The only `IsDefault` button is the modal close button at `TerminalRunner/Program.cs:478`, which is
not part of this sequence.

Replay evidence: an instrumented copy logged `FOCUS listItems -> False`, `TABS VALUE CHANGED -> tabBeta`, then
`FOCUS listItems -> True syncing=True`, `SESSION ENDED`, and an unhandled `InvalidOperationException` with the message
`FocusChanging was not cancelled and the HasFocus value did not change.` The stack was `Arranger.HandleMousePressed` ->
`View.SetHasFocusTrue` -> `View.SetFocus()`, not the Quit handler and not the F10 key handler. The quit activation and
window-key log calls were not reached.

Cause: the Beta-tab mouse click and the prototype's `SyncFromState` focus restoration collided inside Terminal.Gui's
arranger/focus path. Tabs are absent from the model focus order, and `SyncFromState` forcibly restores model focus
(`UiModel/UiClient.cs:20-28`, `TerminalRunner/Program.cs:242-254`, `TerminalRunner/Program.cs:293-298`). The unhandled
focus exception ended the session, which looked like an immediate exit.

Classification: prototype focus-sync glue bug surfaced by Terminal.Gui tab/arranger hit-target behavior. It is not a
deliberate quit action and not a final-library defect determination.

Policy advice: use the replay above as the regression case. Log every pointer event with screen coordinates, resolved
hit view, focused view and command source. Log every quit request with its call site. Handle focus failures instead of
letting them terminate the session. Give Exit no hotkey, no default-accept role and no fallback-focus role; use an
explicit quit command rather than a generic button activation where accidental quit is costly. Separate controls enough
to avoid hit-target ambiguity.

Unknown: the exact resolved native hit view inside `Arranger.HandleMousePressed` was not logged, and other terminal
geometry or theme configurations were not replayed.

## Revision 2 resolution

The original issue analysis above and the failure evidence in `evidence/mouse-replay-debug.log` are retained unchanged.
Revision 2 adds a real wheel-to-`ScrollBy` adapter; vertical wheel replay passes, horizontal wheel encoding remains not
verified. Computed sibling positions and positive `Tabs.TabSpacing` provide visible separation, and shown controls set
`MouseHighlightStates = MouseState.None`; ANSI captures contain no italic SGR 3. Tabs are now focusable in the model,
are included in the focus order, and tab focus/state changes are wired through `Tabs.ValueChanged`. Forced focus skips
tab IDs and catches `InvalidOperationException`. The original list-clicks-then-Beta-tab sequence no longer exits and no
focus exception was observed. Split help and filtered event lines make `P mixed->checked` visible after the idle timer.
See [revision-2 results](evidence/revision-2/RESULTS.md).

## Recommended policy across all five issues

- Keep one adapter boundary for input: mouse wheel, keyboard TabGroup navigation, tab header clicks and button
  activation must all call the same engine-neutral commands.
- Represent focus and tabs explicitly in the model, or explicitly exclude them and suppress native focus entry. Do not
  let a timer overwrite native focus without a model decision.
- Use real layout primitives and padding rather than absolute X guesses. Verify all states that change rendering:
  normal, focus, hover, checked and selected.
- Keep quit out of generic activation paths. Never use the Exit button as fallback focus or default accept target unless
  that is an explicit requirement.
- Do not force native focus from model synchronization while a focus-changing mouse event is in progress. Queue the
  adjustment for a later iteration and log focus failures.
- Replay mouse-only findings where the harness permits it; source analysis identifies missing glue, but direct injection
  is needed to identify exception paths and hit-target behavior.

## Revision 4 focus trace (keyboard navigation, issue 3)

Method: a temporary `HasFocusChanged` log on every native view (removed afterwards) while Herdr injected `Tab`,
`Shift+Tab` and `F6` into pane `wG:p8`. Builds went to a temp output folder because another process held the normal
`bin` DLL.

Observed with the revision 3 code:

- Native focus never reached `btnAction`, `checkEnabled` or `btnChange` by `Tab`, `F6` or click on Action. The status
  line's `focus=btnAction` was model state only; no native focus event fired for it. Native focus started in the Tabs
  group, `Tab` cycled `tabAlpha`/`tabBeta` indefinitely, and `F6` toggled `tabsDemo` -> `btnQuit` -> `listItems`.
- Enabled still toggled by click because activation does not need focus.

Cause 1 (confirmed by the fix test): the `row` container holding Action, Enabled and Change content was a plain `View`
with `CanFocus = false`, so Terminal.Gui skipped its children for focus. This corrects the earlier Issue 3 cause: the
model's focus order and the idle sync were secondary, not the reason the controls were unreachable.

Cause 2 (observed): with `row` focusable, `Tab` went Action -> Enabled -> Change content -> list, then bounced between
the list and `btnChange`, because the nested `row` view acted as a focus boundary with focus restore. Removing `row` and
adding the three controls directly to `groupForm` gives a clean `Tab` cycle, but `Tab` then wraps inside `groupForm` and
never reaches `btnQuit` or the tabs. Setting `TabStop = NoStop` on `groupForm` did not change that. Terminal.Gui
semantics are therefore: `Tab` cycles within the current group, `F6` moves between groups.

Cause 3 (observed): `F6` onto the Tabs group raised a focus event for `tabsDemo`, which has no model ID, so the model
kept its previous focus and the idle sync pulled native focus back. A `HasFocusChanged` handler on `_tabs` now records
the active tab header as model focus.

Changes applied in `TerminalRunner/Program.cs` (the model and `HeadlessSelfCheck` are unchanged):

- Removed the `row` container; Action, Enabled and Change content are added directly to `groupForm`.
- Added the `_tabs.HasFocusChanged` handler above.

Result after the change: `Tab` cycles Action -> Enabled -> Change content -> list -> Action; `F6` moves between the form
group, the tabs and Exit. Headless self-check is unchanged: 18 pass, 0 fail, 9 not run.

Still open: one `F6` in the final run left the model on `btnAction` for several presses, probably because the group
container itself takes focus with no model ID. Plain `Tab` cannot leave `groupForm`; reaching the tabs and Exit needs
`F6`. Whether the engine-neutral contract should expose group navigation (`F6`-style) is a question for #118. The normal
`bin` build could not be refreshed because process 14524 held the DLL, so the revision 4 runs used a temp build of the
same source.

## Revision 4 user feedback

Status at `b4650f7`: the list-edge behaviour is traced below; the other items are described as of revision 4 and await
your disposition. A terminal re-run is in [evidence/rerun-b4650f7/RESULTS.md](evidence/rerun-b4650f7/RESULTS.md).

- Re-run on the committed build: at the top of the list, `Up` hands native focus to the previous control in the form
  group (`btnChange`, then Enabled, then Action), and `Down` at the last item hands focus to `btnAction`. Focus did not
  reach Exit in this host, so the reported "Exit highlighted" was not reproduced; the hand-off itself was.
- Expectation: `Tab` should move between groups (form, tabs, Exit), not only `F6`. Current Terminal.Gui behaviour is
  `Tab` within a group and `F6` between groups, so this needs either remapping in the adapter or a flatter focus tree.
- Selecting Beta in the list and pressing Up twice highlights the Exit button. Likely the list hands focus to a
  neighbour at its edge, or the model's `SelectNextItem`/focus sync disagrees with native focus; not traced.
- There should be a clear keyboard route to the Enabled checkbox and its sibling controls, with Space activating them.
  Result: after the revision 4 `Tab` fix the checkbox is reachable and Space toggles it. Buttons were not activatable.
- Exit button did nothing (only `F10` exited). Cause: the buttons subscribed to `View.Activated`, which Terminal.Gui
  2.6.0 does not raise for a `Button` on Enter, Space or click; buttons raise `Accepting`/`Accepted`. Action, Change
  content, Exit and Side action were all affected. Fix: subscribe to `Accepted`. Retest in Herdr (temp build): Enter,
  Space and a click all activate Action, Enter on Change content changes content, and Enter/Space on a focused Exit
  quits.

### Dispositions (user, 2026-12-08)

| Item | Disposition |
| --- | --- |
| `Tab` should move between groups | Accepted as a finding. Terminal.Gui uses `Tab` within a group and `F6` between groups; record for #118 |
| Up/Down at the list edges hands focus to a neighbour | Accepted as a finding. Native behaviour; record for #118 |
| Keyboard route to the checkbox; button activation and Exit | Accepted as resolved in revision 4 |
| Mouse wheel scrolling | Accepted as a known gap (horizontal wheel unverified); record for #118 |

## Explicit unknowns

- SGR wheel events were replayed in one Herdr pane; other terminals' wheel encoding and timing were not tested.
- Italic rendering severity was not measured; only the style derivation was inspected.
- Native focus traversal was captured key by key in the revision 4 trace below; plain `Tab`/`Shift+Tab` out of the tab
  group and into the top-row controls was untested before that.
- No padded or respaced layout was tested.
- The Beta-tab replay identified the unhandled focus exception but did not log the exact arranger hit view.
