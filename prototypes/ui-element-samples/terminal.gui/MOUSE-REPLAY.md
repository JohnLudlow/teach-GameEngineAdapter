# Mouse replay follow-up

## Objective

Resolve the two user-reported mouse findings that the source-only review could not settle: wheel scrolling and the
Alpha/Beta/Gamma list followed by Beta tab click that exits the sample.

## Method

This replay used Herdr workspace `w1H`, tab `w1H:t1` and terminal pane `w1H:p5`. The app was launched from
`prototypes/ui-element-samples/terminal.gui` with:

```bash
herdr pane run w1H:p5 'dotnet TerminalRunner/bin/Release/net10.0/TerminalRunner.dll'
```

Mouse input was injected as SGR pointer sequences through `herdr pane send-text`. A left click at column `c`, row `r`
used press and release sequences `ESC[<0;c;rM` and `ESC[<0;c;rm`. A wheel-down event used button code 65. Coordinates
are one-based terminal cells, matching the captured 78-column app window.

A left click at `(5,12)` changed selection from `0:Alpha` to `1:Beta`, confirming that the injected pointer events
reached Terminal.Gui. This was the control check before the wheel and tab tests.

## Results

### Wheel scroll — reproduced, no scroll

Five wheel-down events at `(20,15)` left the status line at `scroll=0,0/36,18`. The source-only conclusion stands:
`HasScrollBars` draws scrollbar affordances, but the prototype adds no `MouseBindings` wheel entry and no `MouseEvent`
handler that calls `UiClient.ScrollBy`.

Classification: prototype glue omission, with Terminal.Gui's unbound-by-default wheel behavior as the constraint.

### Beta tab click after list clicks — reproduced, caused by a focus exception

From a fresh app, left clicks at `(5,12)`, `(5,13)` and `(5,14)` selected Alpha, Beta and Gamma, ending at
`sel=2:Gamma`, `tab=tabAlpha`, `focus=listItems`. A left click on the Beta tab header at `(13,19)` immediately exited
the app. A fresh app that clicked only the Beta tab header did not exit, so the prior list interaction is part of the
reproduction.

An instrumented copy of the source was built outside the retained evidence tree. It logged focus, list and tab events,
session end and exceptions without changing behavior. The log is retained as `evidence/mouse-replay-debug.log`. Its
final sequence is:

```text
FOCUS listItems -> True syncing=False
LIST VALUE CHANGED -> 1
LIST VALUE CHANGED -> 2
FOCUS listItems -> False syncing=False
TABS VALUE CHANGED -> tabBeta syncing=False
FOCUS listItems -> True syncing=True
SESSION ENDED
EXCEPTION System.InvalidOperationException: FocusChanging was not cancelled and the HasFocus value did not change.
   at Terminal.Gui.ViewBase.View.SetHasFocusTrue(...)
   at Terminal.Gui.ViewBase.Arranger.HandleMousePressed(Mouse mouseEvent)
   ...
```

The Quit button activation handler was not logged, and no `WINDOW KEY` event was logged. The session ended because of an
unhandled `InvalidOperationException`, not because `btnQuit` or F10 requested a stop. The stack places the failure in
Terminal.Gui's `Arranger.HandleMousePressed` -> `View.SetFocus()` path while the prototype's `SyncFromState` was
reasserting the model's focus on `listItems` after `Tabs.ValueChanged`.

Classification: prototype focus-sync glue bug surfaced by Terminal.Gui's tab/arranger hit-target behavior. It is not a
deliberate quit action and not final-library acceptance evidence.

## Limitations

- Coordinates and event bytes are specific to this Herdr pane, terminal driver and fixed 78 by 38 app window.
- The instrumented copy was a diagnostic aid; the retained prototype source was not changed, and its source hashes are
  unchanged.
- Other terminals' mouse encodings and focus timing were not tested.

## Policy

- Route wheel events through the same engine-neutral scroll command as keyboard scrolling.
- Do not force native focus from model synchronization during a focus-changing mouse event. If a focus adjustment is
  required, queue it for a later iteration and handle focus failures explicitly.
- Log pointer hit targets, focus transitions and stop call sites in any future mouse-capable candidate experiment.

## Revision 2 replay

The original reproduction above is preserved. Revision 2 added a `_mainPanel.MouseEvent` adapter that maps wheel flags
to the same `Scroll(0,-1)`, `Scroll(0,1)`, `Scroll(-1,0)` and `Scroll(1,0)` methods used by H/J/K/L, and set
`mouse.Handled`. In pane `w1H:p7`, SGR button code 65 at `(20,10)` produced `scroll=0,1` with a User Scroll
notification, and code 64 returned to `scroll=0,0`; see `evidence/revision-2/02-wheel-down-one.txt` and
`03-wheel-up.txt`. SGR codes 68 and 69 produced vertical rather than horizontal movement in this host, so horizontal
wheel replay is NOT VERIFIED.

The original Alpha/Beta/Gamma list clicks followed by the Beta tab click at `(13,19)` were replayed in a reset viewport.
The revision-2 run ended at `focus=tabBeta tab=tabBeta sel=2:Gamma`, remained alive after two idle ticks, and recorded a
Tab event instead of the old focus exception; see `evidence/revision-2/13-list-clicks-reset.txt` through
`15-beta-tab-after-idle-reset.txt`. Keyboard Left inside the tab header switched tabs, and F6 moved focus out to
`btnQuit`; see `23-left-in-tabs.txt` and `25-f6-after-tab-content.txt`. Mouse-only hover was not separately injected.
