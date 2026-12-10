# Terminal re-run against the committed source

- Source: `TerminalRunner` Release build at `b4650f7` (HEAD was `e42fef9`, which changes documentation only).
- Host: Herdr pane `wB:pA` (separate pane from the agent), PowerShell, fixed 78x38 Terminal.Gui window.
- Run: 2026-12-08, driven with `herdr pane send-keys` and captured with `herdr pane read --source visible` (`.txt` is
  plain text, `.ansi` keeps styling).
- Method: the input sequence in [TERMINAL-WALKTHROUGH.md](../../TERMINAL-WALKTHROUGH.md), then the revision-3 and
  revision-4 behaviours. Capture file numbers below refer to this folder.
- The idle counter and progress values advance on a timer, so they differ between captures and are not part of any
  check.

| Check | Capture | Result |
| --- | --- | --- |
| V1 start state; V6 idle advance | 01, 02 | Pass: app starts, focus `btnAction`, idle ticks and progress advance with no input |
| V2 tab switch (`b`) | 03 | Pass: `[User] Tab tabAlpha->tabBeta`, focus follows to `tabBeta` |
| V2 selection (`s` `s`) | 04 | Pass: `[User] Selection Beta->Gamma` |
| V3 user toggle (`t`) | 05 | Pass: `[User] Check Unchecked->Checked` |
| V3 programmatic two-step (`p`) | 06, 07 | Pass: `chk=Mixed` observed (06, found by polling), then `[Programmatic] Mixed->Checked` (07) |
| V3 content change (`c`) | 08 | Pass: `ContentChanged ... Items->Items [rev2]` |
| V4 scroll to maximum | 09 | Pass: `scroll=36,18/36,18` |
| V4 horizontal-only and vertical-only | 10, 11, 12 | Pass: `36,0/36,18`, `0,18/36,18`, back to `0,0/36,18` |
| V5 non-modal panel open, activate, close | 13, 14, 15 | Pass: focus `btnSide`, `Activated Side action`, `PanelClosed` restores `tabBeta` |
| V5 modal open, blocks underlying input, close | 16, 17, 18, 19 | Pass: `modal=panelModal`, `s` and `Tab` logged as `Blocked`, `Esc` closes and restores `tabBeta` |
| V6 normal exit (`F10`) and shell usability | 38 | Pass: shell prompt returned and `RERUN-SHELL-OK` printed |
| R4 `F6` cycles groups | 21, 23-f6-to-btnAction | Pass: tab group, `btnQuit`, `btnAction`, then back (3-group cycle) |
| R4 `Tab` cycles inside the form group | 24-tab-in-form-1 to 4 | Pass: `btnAction`, `checkEnabled`, `btnChange`, `listItems`, `btnAction` |
| R4 `Tab` from the tab headers | 20, 22 | Observed, not a defect on its own: `Tab` and `Shift+Tab` switch the selected tab (Alpha/Beta) and never leave the tab group; `F6` is required to leave it |
| R4 button `Accepted` via Enter and Space | 27, 28 | Pass: `[User] Activate btnAction` for both keys |
| R4 list navigation with Up and Down | 29-33 | Pass: selection moves `Gamma->Delta->Gamma->Beta->Alpha (rev2)` and focus stays on the list |
| R4 `Up` at the top of the list highlights Exit | 35, 36, 37 | Not exercised: focus was on `btnAction` rather than the list at the first `Up`, so the reported case was not reproduced either way |
| R4 `Up` at the top of the list (second run) | 41-45 `list-edge` | Reproduced as an edge hand-off: `Up` at `Alpha` moves focus to `btnChange` and continues backwards through the form group; `Down` at `Zeta` moves focus to `btnAction`. Focus reached `btnChange`, not Exit, in this host |
| R4 mouse wheel scroll (vertical, horizontal) | none | Not run: no mouse input was sent |
| R4 mouse click on a tab header while modal | none | Not run |
| R4 `F6` leaving model focus on `btnAction` for several presses | 21, 23 | Not reproduced: each `F6` moved focus (6 and 3 presses) |
| R3 tab-header spacing, checkbox spacing, hover padding | 01 ANSI | Observed: headers adjacent (`TabSpacing = 0`); not assessed against a visual criterion |

## Caveats

- The `p` intermediate state lasts about 650 ms and was caught only by polling; two earlier single-read attempts missed
  it, so a single-read capture is unreliable for this check.
- Captures are text and ANSI snapshots. Colour, hover and mouse behaviour are not judged from them.
- This is the author's re-run under agent control. It is not a substitute for the user's own review of revision 4
  (AC012).
