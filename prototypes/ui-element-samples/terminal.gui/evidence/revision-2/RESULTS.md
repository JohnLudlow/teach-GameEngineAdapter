# Revision 2 results

## Scope

Revision 2 changes only the throwaway prototype under `prototypes/ui-elements/`. Original V1-V6 evidence was left
unchanged. The initial source snapshot is preserved at `evidence/source-snapshot-initial.md`.

Session: approved window `2026-12-07T11:44:41Z` to `15:44:41Z`. Revision-2 work ran around `13:05Z` to `13:12Z`, within
the cap.

Source revision remains `3e35c54e63016a0f344f6b5851689b29133f7535`; branch remains `prototype/60/tui-elements`.

## Build and headless

All three projects built with zero warnings and zero errors at `13:08Z`; see `build.log`.

The revision-2 headless self-check is in `headless-selfcheck.log`.

| Check | Result | Actual |
| --- | --- | --- |
| H-V1 to H-V6 original checks | PASS | 11 original checks still pass. |
| R2-wheel-scroll | PASS | Model path moved 0,0 -> 0,1 -> 1,1 -> 1,0 -> 0,0 with User origin. |
| R2-list-clicks-beta-tab | PASS | Focus and tab become `tabBeta`, selection `2:Gamma`, no `btnQuit` activation. |
| R2-keyboard-tab-nav | PASS | Focus order reaches `tabAlpha` then `tabBeta`; tab state follows focus. |
| R2-p-model-event | PASS | Last non-idle event is `Check/Programmatic/Mixed->Checked`. |
| R2-padding-hover | NOT RUN | Requires real terminal appearance; headless model has no theme. |
| R2-p-visible | NOT RUN | Requires real terminal event-line capture. |
| H-V6-shell | NOT RUN | Requires real terminal exit observation. |

Headless result: PASS, 15 pass, 0 fail, 3 not run, exit code 0.

## Real-terminal setup

Herdr workspace `w1H`, tab `w1H:t1`, calling agent pane `w1H:p1`. Pane `w1H:p6` was created with `--no-focus`, closed,
and replaced by `w1H:p7` for a wider app window. `w1H:p7` was created with `--no-focus` and closed after normal exit.
Focus remained on `w1H:p4`; user focus was not moved.

A stale prototype `TerminalRunner.exe` process from an earlier run held the output DLL. It was stopped before the
revision-2 build; no user or production process was stopped.

Launch command in `w1H:p7`:

```powershell
Set-Location 'C:\src\.herdr\worktrees\teach-GameEngineAdapter\prototype-60-tui-elements\prototypes\ui-elements'; dotnet TerminalRunner\bin\Release\net10.0\TerminalRunner.dll
```

Mouse events were injected with `herdr pane send-text`. Left click at column `c`, row `r` used `ESC[<0;c;rM` then
`ESC[<0;c;rm`. Wheel-down used button code 65, wheel-up 64.

## Revision-2 visual and input checks

| Check | Result | Evidence and actual result |
| --- | --- | --- |
| Vertical wheel down | PASS | `02-wheel-down-one.txt`: `LAST [User] Scroll panelMain 0,0->0,1`; `scroll=0,1/36,18`. |
| Vertical wheel up | PASS | `03-wheel-up.txt`: `LAST [User] Scroll panelMain 0,1->0,0`; `scroll=0,0/36,18`. |
| Horizontal wheel injection | NOT VERIFIED | Codes 68 and 69 did not produce horizontal scroll through Herdr. From `x=5`, code 68 produced `5,1->5,0` and code 69 produced `5,0->5,1`. The adapter code and headless model check exist, but this host encoding was not demonstrated as horizontal input. |
| List clicks then Beta tab | PASS | `13-list-clicks-reset.txt` shows `sel=2:Gamma`. `14-beta-tab-click-reset.txt` shows `focus=tabBeta tab=tabBeta sel=2:Gamma` and a `Tab tabsDemo ... tabBeta` event. `15-beta-tab-after-idle-reset.txt` confirms the app is still alive after two seconds and focus remains `tabBeta`. No quit activation occurred. |
| Original focus exception | AVOIDED, original evidence preserved | The original failure is retained in `MOUSE-REPLAY.md` and `evidence/mouse-replay-debug.log`; revision 2 does not erase it. The revision-2 sequence above completed without the `FocusChanging was not cancelled...` exception. |
| Keyboard tab navigation | PARTIAL (superseded, see `USER-REVIEW-ISSUES.md` "Revision 4 focus trace") | `23-left-in-tabs.txt`: Left moved `tabAlpha` to `tabBeta`. `25-f6-after-tab-content.txt`: F6 moved focus from `tabBeta` to `btnQuit`; `20-f6-again.txt` shows F6 later moved to `listItems`. Model focus followed each tab change. |
| Screenshot overlap / padding | PASS | `01-start.txt` row 5 shows `⟦ Action ⟧  ☐ Enabled  ⟦ Change content ⟧` with visible gaps. Row 19 shows `╭─────╮  ╭────╮`, a visible two-cell tab gap. |
| Italic hover styling | REMOVED ON SHOWN CONTROLS | ANSI captures contain no SGR `ESC[3m`; `01-start.ansi`, `14-beta-tab-click-reset.ansi` and `26-p-visible.ansi` were checked. Hover was not separately injected; the result relies on `MouseHighlightStates = MouseState.None` plus the ANSI inspection. |
| P command visibility | PASS | `26-p-visible.txt` and `27-p-visible-after-idle.txt` both show `P mixed->checked` on help line 2 and `LAST #265 [Programmatic] Check checkEnabled Mixed->Checked - Activation`. The event survives the one-second timer because idle and progress notifications are filtered from that line. |
| Normal exit and shell | PASS | `28-exit.txt` shows the app exited; `29-shell-usability.txt` shows `R2_SHELL_USABLE` and the prototype directory. |

## Limitations

- Mouse encodings and focus timing are specific to the Herdr pane, terminal driver and fixed 78 by 38 app window.
- Horizontal wheel replay is not verified on this host; do not claim horizontal wheel support from this evidence.
- Hover appearance was not driven by a separate pointer-move event; the evidence is the explicit property change and
  absence of italic SGR in captures.
- These are prototype observations only. They do not accept a final library or clear production gates.
