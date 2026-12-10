# Evidence log

This log records the provisional Terminal.Gui 2.6.0 prototype for issue JohnLudlow/GameEngineAdapter#60. Real-terminal
observations are kept separate from deterministic headless checks. Headless results do not prove terminal appearance,
native focus or shell cleanup.

## Session identity

- Issue: JohnLudlow/GameEngineAdapter#60, parent Recon Map #49.
- Approved four-hour window: start `2026-12-07T11:44:41Z`, cap `2026-12-07T15:44:41Z`.
- The original run and revisions 2 and 3 are timestamped within the window (last recorded artefact: revision-3 headless
  run at `2026-12-07T13:42:09Z`). No extension was approved. Revision 4 has no recorded timestamps, so whether it fell
  inside the window cannot be established from the retained artefacts; see
  [Currency of the evidence](#currency-of-the-evidence).
- Base revision: `3e35c54e63016a0f344f6b5851689b29133f7535`. This is the checkout the experiment started from, not the
  tested source. The tested source is committed on the branch (`f8ba960`, moved in `4d82538`, cleaned in `b4650f7`);
  hashes are in [SOURCE-SNAPSHOT.md](SOURCE-SNAPSHOT.md).
- Branch: `prototype/60/tui-elements`, pushed to `origin`. Pull request #3 targets `main`.
- Worktree: recorded during the session as `C:/src/.herdr/worktrees/teach-GameEngineAdapter/prototype-60-tui-elements`;
  it is now `C:/src/git/.herdr/worktrees/teach-GameEngineAdapter/prototype-60-tui-elements`.
- Output: `prototypes/ui-element-samples/terminal.gui/` in that worktree.
- Herdr: workspace `w1H`, tab `w1H:t1`, calling agent pane `w1H:p1`, final terminal pane `w1H:p4`.
- Early narrow pane `w1H:p3` was created, found unsuitable and closed. It was created by this session.
- Operating system: Windows, x64, PowerShell in the Herdr terminal pane.
- SDK pin: prototype `global.json` selects installed `10.0.404` with `latestPatch`; global default before pinning was
  `11.0.100`.
- Terminal geometry changed externally during the session; the final app uses a fixed 78 by 38 window so content still
  exceeds its panel viewport.

## Preflight commands and results

Commands were run from `prototypes/ui-element-samples/terminal.gui` (originally `prototypes/ui-elements`) and captured
in `evidence/preflight-commands.log`.

```bash
dotnet --version
dotnet --list-sdks
dotnet restore TerminalRunner/TerminalRunner.csproj
dotnet restore HeadlessSelfCheck/HeadlessSelfCheck.csproj
dotnet build UiModel/UiModel.csproj -c Release --no-restore
dotnet build TerminalRunner/TerminalRunner.csproj -c Release --no-restore
dotnet build HeadlessSelfCheck/HeadlessSelfCheck.csproj -c Release --no-restore
dotnet list TerminalRunner/TerminalRunner.csproj package --include-transitive
dotnet list HeadlessSelfCheck/HeadlessSelfCheck.csproj package --include-transitive
```

- The checkout had no `global.json` before this prototype. The issue's pin claim was not backed by an existing checkout
  pin.
- Installed SDKs were `10.0.400`, `10.0.404` and `11.0.100`; runtimes included .NET 10 and .NET 11. No SDK was
  installed.
- `dotnet --version` in the prototype directory returned `10.0.404` after adding the prototype-local pin.
- All three projects restored and built with zero warnings and zero errors.
- `HeadlessSelfCheck` has no package references: `No packages were found for this framework`.
- NuGet sources were nuget.org and the Visual Studio offline folder. Every resolved package reported nuget.org as its
  source.

## Dependency and licence graph

The full resolved graph is in `evidence/dependency-licenses.md`; machine output is in `evidence/packages.json`.

- Candidate: `Terminal.Gui 2.6.0`, MIT, nuget.org.
- Top-level project dependency: only `Terminal.Gui`.
- Transitive count: 27 packages.
- Licence expressions: 27 MIT packages and `Markdig 1.4.2` under BSD-2-Clause.
- No GPL, AGPL, LGPL, SSPL or other non-permissive licence was found; no licence approval was needed.
- Notable resolved versions: `ColorHelper 1.8.1`, `JetBrains.Annotations 2026.2.0`, `Microsoft.Extensions.* 11.0.0`,
  `Onigwrap 1.0.11`, `System.IO.Abstractions 23.0.1`, `TestableIO.System.IO.Abstractions 23.0.1`, `TextMateSharp 2.0.5`,
  `TextMateSharp.Grammars 2.0.5`, `Wcwidth 5.0.2`.

## Deterministic headless evidence

The final headless run is `evidence/headless-selfcheck.log`. It used only `UiModel`; no Terminal.Gui reference and no
terminal initialisation. An earlier failed expectation run is retained at `evidence/headless-selfcheck-first-run.log`.

| Check | Inputs | Expected outcome | Actual assertion | Result |
| --- | --- | --- | --- | --- |
| H-V1 | Construct default fake control set. | All eight control kinds, panel to group to child nesting, horizontal and vertical layouts. | `kinds=Button,Label,List,CheckBox,Panel,Group,Tabs,Progress`; `groupParent=panelMain`; `nestedChildren=True`; both layouts present. | PASS |
| H-V2 | `ScrollBy(panelMain,+36,+18)`, then `ScrollBy(panelMain,-100,-100)`. | Clamp to 36,18 then 0,0; User origin on both events. | First applied `36,18`; second applied `-36,-18` to `0,0`; both events `User`. | PASS |
| H-V3-modal-block | Open modal; Activate `btnAction`; SetFocus `listItems`; AdvanceFocus +1. | Underlying activation and focus blocked; focus may move only to modal descendant. | `activate=False`, `underlyingFocus=False`, focus `btnCloseModal`, two `User` Blocked events. | PASS |
| H-V3-nonmodal-permits | Open non-modal; Activate `btnSide`. | Activation permitted and event has User origin. | `activate=True`, `side=panelSide`, last event `Activate/User/btnSide`. | PASS |
| H-V3-restore | Focus `listItems`; open modal; close with Restore. | Prior eligible focus restored. | Focus `listItems`; PanelClosed detail `Restored eligible prior focus`. | PASS |
| H-V3-fallback | Focus `btnAction`; mark unavailable; open modal; close with Fallback. | Focus moves to agreed fallback `btnQuit`. | Focus `btnQuit`; PanelClosed detail `Used agreed fallback`. | PASS |
| H-V3-empty | Focus `listItems`; open non-modal; close with Empty. | Focus safely empty. | Focus `(none)`; PanelClosed detail `Left focus empty`. | PASS |
| H-V4 | Focus list, select Gamma, select tabBeta, scroll 5,4, then change label and list content. | Focus, tab, selection and scroll survive; ContentChanged events emitted. | Before and after both `focus=listItems; tab=tabBeta; selection=2; scroll=5,4`; two ContentChanged events; label text `Status: ready [rev2]`. | PASS |
| H-V5-events | User toggle; programmatic Mixed then Checked. | Origins and transitions distinguishable. | `Check/User/Unchecked->Checked/Activation`; `Check/Programmatic/Mixed->Checked/Activation`. | PASS |
| H-V5-single-selection | Select item 4 then advance twice. | Selection clamps at last item with one selection value. | `selection=5`, `selectionValues=1`, three Selection events. | PASS |
| H-V6-idle | AdvanceIdle three times with no user input. | Tick 3, determinate 0.3, indeterminate 3, Programmatic origins. | `tick=3`, `determinate=0.3`, `indeterminate=3`, text `Idle tick 3`, all Idle and Progress events Programmatic. | PASS |
| H-V6-shell | Not applicable to headless. | Shell usability must be observed in a real terminal. | Explicitly not run; reason recorded. | NOT RUN |

Final headless result: pass, 11 PASS, 0 FAIL, 1 NOT RUN, exit code 0. The earlier failed run had H-V3-modal-block FAIL
because the check expected focus to stay on an underlying control. The model correctly moved focus within the modal to
`btnCloseModal`; the expectation was corrected and the first log retained.

## Real-terminal observations

Visible output was captured while the app was running with `herdr pane read <pane> --source visible --format ansi` and
`--format text`. Final captures are under `evidence/terminal/`. Alternate-screen rows do not enter ordinary host
scrollback, so `TERMINAL_EXIT_CLEAN` was not visible after exit; shell usability was checked separately.

| Step | Inputs and command path | Expected | Actual visible result | Result |
| --- | --- | --- | --- | --- |
| V1 composition | Start app; `evidence/terminal/01-start.txt`. | Button, label, list, checkbox, panel, group, tabs, progress; nested layout. | All eight appeared. `panelMain` contained `groupForm`; group contained a horizontal row and vertical stack; `Tabs` showed Alpha/Beta; determinate and marquee progress were drawn. | PASS |
| V6 idle | Wait from tick 3 to tick 7 with no input; `01-start.txt`, `02-idle-advanced.txt`. | Progress and indicator advance without input. | `idle=3` to `idle=7`; `det=30%` to `70%`; `ind=3` to `7`; last event remained Programmatic progress. | PASS |
| V1 tabs and V4 tab preservation | `b`; `03-tab-beta.txt`. | Tab selection changes on same logical control. | `tab=tabBeta` and `Tab Beta content` visible; other state unchanged. | PASS |
| V5 selection | `s s`; `04-selection.txt`. | Single selection advances and emits User event. | `sel=0:Alpha` became `sel=2:Gamma` in final capture. The timer overwrote the event line before capture; an earlier capture in `evidence/terminal-run-2-resized/04-selection.txt` showed `LAST [User] Selection listItems Beta->Gamma`. | PASS |
| V5 user checkbox | `t`; `05-check-user.txt`. | User checked activation. | `chk=Checked`; `LAST #36 [User] Check checkEnabled Unchecked->Checked - Activation`. | PASS |
| V5 programmatic checkbox | `p`; `06-check-programmatic.txt`. | Programmatic Mixed to Checked activation. | `LAST #40 [Programmatic] Check checkEnabled Mixed->Checked - Activation`. | PASS |
| V4 content preservation | `c`; `07-content-change.txt`. | Same controls change content while focus, tab, selection and scroll stay valid. | `Status: ready [rev2]` and `Alpha (rev2)` appeared; header still `focus=btnAction tab=tabBeta sel=2:Gamma chk=Checked`; scroll stayed `0,18` from the preceding step. | PASS |
| V2 horizontal scroll | 36 times `l`; `08a-horizontal-target.txt`. | Horizontally overflowing content becomes reachable. | `scroll=36,0/36,18`; `RIGHT-EDGE: horizontal scroll target` became visible. | PASS |
| V2 vertical scroll | 36 times `h`, then 18 times `j`; `08b-vertical-target.txt`. | Vertically overflowing content becomes reachable. | `scroll=0,18/36,18`; `BOTTOM-ROW: vertical scroll target` became visible. | PASS |
| V2 combined clamp | 36 times `l`, 18 times `j`; `08-scrolled.txt`. | Scroll clamps at content maximum. | `scroll=36,18/36,18`; User Scroll event reached `36,18`. | PASS |
| V3 non-modal | `n`; `09-nonmodal-open.txt`. | Non-modal panel permits interaction with its controls. | Side panel visible, `side=panelSide`, focus moved to `btnSide` with `LAST [User] Focus btnSide btnAction->btnSide`. | PASS |
| V3 non-modal activation | `enter` with retries; `10-*.txt`. | Side button activation permitted. | Focus remained `btnSide` and no Blocked event appeared. The one-second idle timer overwrote the activation line before capture in every attempt; headless H-V3-nonmodal-permits records the event explicitly. | PASS with limitation |
| V3 non-modal close | `esc`; `11-*.txt`. | Focused panel close restores eligible prior focus. | `side=none`; focus restored to `btnAction`. | PASS |
| V3 modal | `m`; `12-modal-open.txt`. | Modal opens and blocks underlying interaction. | Dialog titled `MODAL — underlying controls blocked` appeared above the main window. | PASS |
| V3 modal block | `s`, `tab`; `13-modal-blocked.txt`. | Underlying input blocked. | `modal=panelModal`; `LAST #300 [User] Blocked btnAction->(none) - modal blocks underlying key input`. The custom Blocked-count label was not visible, recorded as glue cost. | PASS |
| V3 modal close | `esc`; `14-modal-closed.txt`. | Modal closes and restores eligible prior focus. | `modal=none`; focus `btnAction`; dialog remnants remained outside the fixed app frame in the terminal viewport. | PASS with limitation |
| V6 normal exit | `f10`; `15-exit-visible.txt`. | App exits normally. | Alternate-screen app ended and the shell prompt returned. Exit marker was not in scrollback. | PASS |
| V6 shell usability | `Write-Output 'SHELL_USABLE_AFTER_EXIT_FINAL'; Get-Location`; `16-shell-usability.txt`. | Same pane accepts commands after exit. | Marker printed and PowerShell returned the prototype directory. | PASS |

Not run in the real terminal: fallback focus recovery, empty focus recovery and deterministic assertions of event
origins. These are covered only by the headless checks and are not claimed as native focus observations.

## V1-V6 result summary

| Check | Real terminal | Headless model | Notes |
| --- | --- | --- | --- |
| V1 composition/layout | PASS | PASS | `Tabs` replaces the older `TabView` API in 2.6.0. |
| V2 scrolling | PASS | PASS | Required explicit content size, scrollbar flags and custom keys. |
| V3 modality/focus | PASS with limitations | PASS | Restore observed natively; fallback and empty are headless only. |
| V4 preservation | PASS | PASS | Native event line can be overwritten by the idle timer. |
| V5 events/transitions | PASS with limitation | PASS | User and programmatic origins visible for checkbox; selection event captured in earlier run. |
| V6 idle/exit | PASS | PASS for model, NOT RUN for shell | Shell usability observed only in the real terminal. |

## AC001-AC014 map

| AC | Status | Evidence |
| --- | --- | --- |
| AC001 | PASS | SDK and build preflight in `preflight-commands.log`; 10.0.404 pinned and all projects built. |
| AC002 | PASS | `dependency-licenses.md` and `packages.json`; all licences MIT or BSD-2-Clause. |
| AC003 | PASS | V1 terminal capture `terminal/01-start.txt`. |
| AC004 | PASS | V2 terminal captures `terminal/08a-horizontal-target.txt` and `08b-vertical-target.txt`. |
| AC005 | PASS with limitations | Terminal modal/non-modal/restore plus headless fallback and empty cases; no native fallback or empty observation. |
| AC006 | PASS | Terminal `terminal/07-content-change.txt` and headless H-V4. |
| AC007 | PASS | Terminal `terminal/05-check-user.txt`, `06-check-programmatic.txt`; headless H-V5 checks. |
| AC008 | PASS | Terminal `terminal/01-start.txt` and `02-idle-advanced.txt`; headless H-V6-idle. |
| AC009 | PASS | Terminal `terminal/16-shell-usability.txt`, checked separately after alternate-screen exit. |
| AC010 | PASS | `HeadlessSelfCheck.csproj` has no Terminal.Gui package; `headless-selfcheck.log` lists inputs, expected, actual and result. |
| AC011 | PASS | This log plus `environment.txt`, package logs and captured commands, inputs and outputs. |
| AC012 | USER REVIEWED | User reviewed the revision-4 feedback on 2026-12-08 and recorded dispositions in [USER-REVIEW-ISSUES.md](USER-REVIEW-ISSUES.md#dispositions-user-2026-12-08). |
| AC013 | HANDED OFF | Handoff comments posted 2026-12-08 on GameEngineAdapter [#116](https://github.com/JohnLudlow/GameEngineAdapter/issues/116#issuecomment-7534614913), [#117](https://github.com/JohnLudlow/GameEngineAdapter/issues/117#issuecomment-7534615386), [#118](https://github.com/JohnLudlow/GameEngineAdapter/issues/118#issuecomment-7534615778) and [#49](https://github.com/JohnLudlow/GameEngineAdapter/issues/49#issuecomment-7534616194), plus a summary on [#60](https://github.com/JohnLudlow/GameEngineAdapter/issues/60#issuecomment-7534626221). No production completion, library acceptance or delivery gate is claimed. |
| AC014 | PASS | Retention record below; branch and worktree kept, no push, PR, merge or deletion. |

## Revision 2 evidence

Original V1-V6 evidence is unchanged. Revision 2 sources, build logs, headless output and terminal captures are under
`evidence/revision-2/`. The initial source snapshot is preserved at `evidence/source-snapshot-initial.md`, and
`SOURCE-SNAPSHOT.md` now records revision-2 hashes.

- Build: all three projects succeeded with zero warnings and zero errors at `2026-12-07T13:08Z`.
- Headless: PASS, 15 pass, 0 fail, 3 not run. R2 wheel, list-to-tab, keyboard-tab and P-model checks pass; padding/hover
  and P-visible are explicitly not run headlessly.
- Terminal: vertical wheel down/up PASS; horizontal wheel NOT VERIFIED in this Herdr host; list clicks then Beta tab
  PASS with no exit and no focus exception; keyboard tab navigation PASS; padding separation PASS; no italic SGR 3 in
  ANSI captures; P event visibility PASS and retained after idle; normal exit and shell usability PASS.
- Panes: `w1H:p6` and `w1H:p7` were created with `--no-focus`. `p6` was closed before use; `p7` was used and closed
  after exit. Focus remained on `w1H:p4`.
- Full check-by-check evidence: [revision-2 results](evidence/revision-2/RESULTS.md).

## Revision 3 evidence

Revision-3 build log, headless output and terminal captures are under `evidence/revision-3/`. Build and headless run at
`2026-12-07T13:41:53Z` to `13:42:09Z`; the headless result is PASS, 18 pass, 0 fail, 9 not run.

| Check | Result | Evidence |
| --- | --- | --- |
| R3-p-two-step (headless) | PASS | Mixed set first, Checked after a delayed timeout; last event `Check/Programmatic/Mixed->Checked`. |
| R3-modal-close-repeat (headless) | PASS | Two open/close cycles leave modal state empty and record two `PanelClosed` events. |
| R3-modal-blocks-tab (headless) | PASS | `SelectTab(tabBeta)` while modal returns false, tab stays `tabAlpha`, User `Blocked` event recorded. |
| P intermediate and final glyphs (terminal) | PASS | `02-p-intermediate.txt` shows `chk=Mixed`; `03-p-final.txt` shows `chk=Checked` with `[Programmatic] Check ... Mixed->Checked`. |
| Modal remnants after close (terminal) | Fixed | `05-modal-closed-remnants.txt` retains the failure; after positioning the dialog, `08-modal-closed.txt` shows none. Repeat open/close in `09-*` and `10-*`. |
| Tab click while modal (terminal) | Observed, not assessed | `17-*` and `18-*`: with the modal open and tab `tabBeta` selected, a pointer click left tab and focus on `tabBeta` and recorded no new event (last event stays `PanelOpened`). The click target and expected outcome are not recorded in a results file, so this is not claimed as a pass. `19-*` closes the modal and restores `tabBeta`. |
| Checkbox/tab-header spacing (headless) | NOT RUN | Requires a real terminal; see the tab spacing note below. |

Tab spacing note: the revision-2 results and `FINDINGS.md` state `Tabs.TabSpacing` was set to 2, and
`evidence/revision-2/01-start.txt` shows a gap (`│Alpha│  │Beta│`). The committed source has `TabSpacing = 0`
(`TerminalRunner/Program.cs` line 155) and `evidence/revision-3/01-start.txt` shows adjacent headers (`│Alpha││Beta│`).
The cause of the change is not recorded.

## Revision 4 evidence

Revision 4 addressed the review feedback on keyboard navigation and button activation. It is documented in
[USER-REVIEW-ISSUES.md](USER-REVIEW-ISSUES.md#revision-4-focus-trace-keyboard-navigation-issue-3) and has
**no committed terminal captures**: runs used a temporary build in Herdr pane `wG:p8` because another process held the
normal output DLL, and the temporary `HasFocusChanged` logging was removed afterwards. The results are therefore the
author's recorded observations, not reproducible evidence.

- Native focus was unreachable for Action, Enabled and Change content because their container was not focusable. The
  container was removed and the controls added directly to the group. `Tab` now cycles within the form group; `F6` moves
  between groups.

- A `_tabs.HasFocusChanged` handler now records the active tab header as model focus.

- Buttons subscribed to `View.Activated`, which Terminal.Gui 2.6.0 does not raise for `Button`; they now subscribe to
  `Accepted`, and Enter, Space and click activate Action, Change content and Exit.

- Open items: `Tab` does not move between groups, Up from the list highlights Exit, and one `F6` left model focus on
  `btnAction` for several presses.

## Currency of the evidence

The V1-V6 terminal observations and the AC map above come from the original run, with revision 2 and 3 additions.
Revision 3 and 4 changed `TerminalRunner/Program.cs` (and the headless self-check for revision 3) after the original
captures, so those captures do not demonstrate the committed source; the re-run below does.

- Re-verified at `b4650f7` on 2026-12-08: all three projects build with zero warnings and zero errors, and the headless
  self-check passes with 18 pass, 0 fail, 9 not run, matching the revision-3 log. This does not cover terminal
  behaviour.
- Terminal re-run at `b4650f7` on 2026-12-08: V1-V6, shell usability, and the revision-4 `Tab`, `F6` and button
  behaviours pass. See [evidence/rerun-b4650f7/RESULTS.md](evidence/rerun-b4650f7/RESULTS.md).
- Still not run at the committed source: mouse wheel scrolling, mouse click while modal, and the "Up from the list
  highlights Exit" case. The revision-3 visual criteria (spacing, hover padding) were observed but not assessed.
- `evidence/final-status.txt` and `evidence/environment.txt` describe the original run only.

## Retention and disposal record

- Retain: `README.md`, this evidence log, `FINDINGS.md`, `SOURCE-SNAPSHOT.md`, `TERMINAL-WALKTHROUGH.md`, `evidence/`,
  all project sources and project files.
- Retain for comparison/final selection: issue #118 owners can inspect the evidence without adopting the code.
- Discard from production consideration: all `UiModel`, `TerminalRunner` and `HeadlessSelfCheck` code; no production
  interfaces, adapters, game screens or solution references were changed.
- Branch and worktree are kept. The branch was pushed and pull request #3 was opened by the user; no merge, branch
  deletion or worktree deletion has been performed. Handoff comments were posted on #116, #117, #118, #49 and #60 on
  2026-12-08; the #60 body, acceptance checkboxes and issue state are unchanged.
- `GameEngineAdapter` submodule was not initialised or modified.
- `bin/` and `obj/` output was committed in `f8ba960` and removed in `b4650f7`; both are now ignored.
- `evidence/final-status.txt` records the original run's git status (only `prototypes/` untracked) and is historical.
