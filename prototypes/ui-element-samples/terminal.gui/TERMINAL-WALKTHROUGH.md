# Terminal walkthrough

This file records the reproducible real-terminal run for issue #60. The final run used Herdr workspace `w1H`, tab
`w1H:t1`, calling pane `w1H:p1` and terminal pane `w1H:p4`. All background pane commands used `--no-focus`; user focus
remained in `w1H:p1`.

## Pane setup

The first sibling pane `w1H:p3` was created with
`herdr pane split --current --direction right --ratio 0.65 --cwd "$PWD" --no-focus`. It was only 42 columns wide, and
Terminal.Gui warned that `ListView` was disabled below 50 columns. It was closed with `herdr pane close w1H:p3`.

The final pane was created with:

```bash
herdr pane split --current --direction right --ratio 0.35 --cwd "$PWD" --no-focus
```

It returned `w1H:p4`. Its initial Herdr rectangle was 78 by 40. The layout later changed externally to 280 by 77
overall, with `w1H:p4` at 182 by 77. The final app therefore set a fixed 78 by 38 window so the panel still had a 54 by
14 viewport over 90 by 32 content.

## Launch

The terminal pane runs PowerShell, so the launch command used Windows paths:

```bash
herdr pane run w1H:p4 "Set-Location 'C:\src\.herdr\worktrees\teach-GameEngineAdapter\prototype-60-tui-elements\prototypes\ui-element-samples\terminal.gui'; dotnet TerminalRunner\bin\Release\net10.0\TerminalRunner.dll"
```

The same pane was used for every input. Visible evidence was captured while the app was running:

```bash
herdr pane read w1H:p4 --source visible --format ansi
herdr pane read w1H:p4 --source visible --format text
```

Alternate-screen rows do not enter ordinary host scrollback, so each visible capture had to be made before exit.

## Final input sequence

The final evidence directory is `evidence/terminal/`. Each input was sent with `herdr pane send-keys w1H:p4 <keys>`.

| Order | Input | Purpose | Capture |
| --- | --- | --- | --- |
| 0 | Wait 4 seconds after launch | V1 initial composition and first idle state | `01-start.ansi`, `01-start.txt` |
| 1 | Wait 3 more seconds, no input | V6 idle advance | `02-idle-advanced.ansi`, `02-idle-advanced.txt` |
| 2 | `b` | Switch tab from Alpha to Beta | `03-tab-beta.ansi`, `03-tab-beta.txt` |
| 3 | `s s` | Advance single selection to Gamma | `04-selection.ansi`, `04-selection.txt` |
| 4 | `t` | User checkbox activation | `05-check-user.ansi`, `05-check-user.txt` |
| 5 | `p` | Programmatic Mixed to Checked activation | `06-check-programmatic.ansi`, `06-check-programmatic.txt` |
| 6 | `c` | Same-control content change | `07-content-change.ansi`, `07-content-change.txt` |
| 7 | `l` x36, `j` x18 | Scroll to content maximum | `08-scrolled.ansi`, `08-scrolled.txt` |
| 8 | `k` x18 | Return to horizontal-only scroll | `08a-horizontal-target.ansi`, `08a-horizontal-target.txt` |
| 9 | `h` x36, `j` x18 | Return to vertical-only scroll | `08b-vertical-target.ansi`, `08b-vertical-target.txt` |
| 10 | `n` | Open non-modal side panel | `09-nonmodal-open.ansi`, `09-nonmodal-open.txt` |
| 11 | `enter` | Activate side button | `10-nonmodal-activate.ansi`, `10b-*.ansi`, `10c-*.txt` |
| 12 | `esc` | Close non-modal panel | `11-*.txt` |
| 13 | `m` | Open modal dialog | `12-modal-open.ansi`, `12-modal-open.txt` |
| 14 | `s tab` | Attempt underlying interaction while modal | `13-modal-blocked.ansi`, `13-modal-blocked.txt` |
| 15 | `esc` | Close modal and restore focus | `14-modal-closed.ansi`, `14-modal-closed.txt` |
| 16 | `f10` | Normal exit | `15-exit-visible.txt` |
| 17 | Shell command after exit | Verify same pane still works | `16-shell-usability.txt` |

Multiple letter keys were sent in one command, for example:

```bash
herdr pane send-keys w1H:p4 s s
keys=(); for i in $(seq 1 36); do keys+=(l); done
herdr pane send-keys w1H:p4 "${keys[@]}"
```

## Shell cleanup check

After `f10`, the app left alternate screen and the shell prompt returned. A separate command verified that the same pane
accepted input:

```bash
herdr pane run w1H:p4 "Write-Output 'SHELL_USABLE_AFTER_EXIT_FINAL'; Get-Location"
herdr pane read w1H:p4 --source recent-unwrapped --lines 20 --format text
```

The marker `SHELL_USABLE_AFTER_EXIT_FINAL` and the prototype directory were printed. The `TERMINAL_EXIT_CLEAN` marker
written by the app was not present in scrollback because of the alternate-screen limitation; this is recorded rather
than treated as a shell failure.

## Earlier runs retained

- `evidence/terminal-run-1/` contains an earlier 78-column run before the fixed-window change. It includes a graceful
  exit and the first shell-use check.
- `evidence/terminal-run-2-resized/` contains the run where the terminal layout changed externally to a much wider
  viewport. It demonstrates why the fixed window was needed and includes an early captured `[User] Selection` event.
- `evidence/headless-selfcheck-first-run.log` retains the failed self-check expectation from the first headless run.
