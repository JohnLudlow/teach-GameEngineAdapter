# Evidence: #126 SharpConsoleUI

## Readability follow-up — 2026-12-11

Source is ready for copying from the canonical sample directory:
`C:/src/git/.herdr/worktrees/teach-GameEngineAdapter/prototype-126-sharpconsoleui/prototypes/ui-element-samples/sharpconsoleui/`.
Runner composition and application glue now have named types/methods; existing self-check scenarios are grouped
without changing assertions or execution order. UiModel was not edited and still matches the Terminal.Gui model
(`diff -r`, excluding bin/obj, returned no differences).

Validation from the sample directory:

```bash
dotnet build TerminalRunner/TerminalRunner.csproj -c Release --no-restore
dotnet build HeadlessSelfCheck/HeadlessSelfCheck.csproj -c Release --no-restore
dotnet HeadlessSelfCheck/bin/Release/net10.0/HeadlessSelfCheck.dll
```

Both builds succeeded with zero warnings/errors. Existing self-check: **18 pass, 0 fail, 9 not run**.
Logs are under `evidence/readability/`. An initial `dotnet run` attempt timed out without output;
the explicit no-restore build plus DLL execution above completed. The idle source strings retain the exact
pre-refactor em dash: `Idle tick {State.IdleTick} — no input received` (and the initial tick-0 equivalent).
The hyphen in the follow-up captured log is a console capture/encoding difference, not a source-string edit.
UiModel and its idle strings were not changed. No claim of byte-identical captured console output.
Native interactions were **not rerun after refactoring**. Prior terminal evidence below describes the earlier source.

The user reports excellent responsiveness/stability and fewer observed issues than Terminal.Gui;
this is a user observation, not automated comparative proof. See [local evidence index](evidence/INDEX.md)
for the media inventory: no screenshots/video were found locally and nothing was uploaded.
No commits or GitHub writes. Parent handles issue updates.

## Original prototype evidence

Executed 2026-12-10 UTC, Windows / PowerShell in Herdr. Work began approximately 23:02 UTC;
completed well within the two-hour cap. Demo tab `wB:tF`, pane `wB:pH`, created with `--no-focus`.
No existing pane was closed or focused. Source and evidence are confined to this directory.

## Preflight and reproducibility

- Read `gh issue view 126 --repo JohnLudlow/GameEngineAdapter`, Terminal.Gui README/FINDINGS and unchanged model.
- Installed default SDK was 11.0.101; selected installed 10.0.405, pinned with rollForward disabled.
- NuGet index and local package confirmed SharpConsoleUI 2.11.1. Exact PackageReference and lock retained.
- `evidence/sdk.txt`, `packages.txt`, `sharpconsoleui.nuspec`, `licenses.txt`, `restore.log` record environment/graph.
- Main package MIT was confirmed before terminal execution. Complete transitive license inventory was recorded later:
  **AC001 is partial**, not fully preflight-complete. StbImageWriteSharp has no declared package license; not resolved.
  A first inventory command mistakenly used `[2.11.1]` as a directory; corrected main-package entry is appended.
- `evidence/upstream-examples.md` is mutable upstream master context, not version-specific API authority.
  `api-index.txt` comes from installed 2.11.1 XML documentation.

Commands from this directory:

```bash
dotnet restore TerminalRunner/TerminalRunner.csproj
dotnet list TerminalRunner/TerminalRunner.csproj package --include-transitive
dotnet build TerminalRunner/TerminalRunner.csproj -c Release --no-restore
dotnet run --project HeadlessSelfCheck/HeadlessSelfCheck.csproj -c Release
dotnet --info
```

First build: FAIL, four API-assumption errors; `build-first.log`. Final build: PASS, zero warnings/errors;
`build.log`. One combined build/headless tool invocation timed out before the self-check completed;
separate rerun completed successfully. No package substitutions or SDK installations.

## Headless evidence — unchanged model only

`evidence/headless-selfcheck.log`: **18 PASS, 0 FAIL, 9 NOT RUN**, ending 23:12:52 UTC.
Scenarios include V1 composition, V2 clamping, modal blocking/non-modal access, restore/fallback/empty focus,
V4 state preservation, V5 origin/selection/checkbox transitions and V6 idle updates.
These assertions do not instantiate SharpConsoleUI, verify rendering, native focus, input or terminal cleanup.
The copied self-check retains Terminal.Gui-era naming. Source equality checked with `diff -r` excluding bin/obj.

## Real-terminal V1–V6

| Scenario | Inputs / expected | Observed / status | Evidence |
| --- | --- | --- | --- |
| V1 composition/layout | Launch; visible nested form, buttons, checkbox, list, tabs, progress | Representative PASS: controls render in fixed centered window. Separate horizontal group layout not run. | terminal-start.txt |
| V2 both-direction scroll | L/L/J/J then H/K; positive offsets then reduced offsets | Partial: native X/Y=3,3 captured; vertical offsets also advance through keyboard/wheel. Exact forward/reverse capture pair not reliable. Model scroll events not wired. | terminal-scroll.txt, terminal-mixed.txt, terminal-wheel.txt |
| V3 modality/recovery | F2, attempt underlying shortcuts, Tab/Enter Close; F3 non-modal | Partial: modal visible, underlying F5/F6/F4 did not update while modal in first run; close emits Restore and removes overlay. Native recovery branches and non-modal underlying activation not run. | terminal-modal.txt, terminal-modal-close.txt, terminal-nonmodal.txt |
| V4 state preservation | F6/F4 on retained controls | Partial: changed list rev2, selection=0/tabAlpha and scroll=3,3 retained in content snapshot. Native focus/model diverge; non-default selection/tab case not run. | terminal-content.txt |
| V5 event origin/selection/checkbox | F5 Mixed then F6 Checked; list/tab native callbacks | Partial/FAIL for native Mixed: Programmatic Unchecked->Mixed event visible, native glyph remains boolean. Checked visible in later capture. Selection transition and mouse-origin distinction not established. | terminal-mixed.txt, terminal-modal-close.txt |
| V6 idle/normal exit | Wait without input; F10; execute shell marker | Partial PASS: idle tick advances and native progress bars render; normal exit marker and subsequent shell command visible. Native indeterminate motion not measured separately. | terminal-start.txt, terminal-normal-exit.txt, terminal-shell-reuse.txt |

## Terminal commands and input records

```bash
herdr tab create --cwd "$PWD" --label "SharpConsoleUI preflight" --no-focus
herdr tab rename wB:tF "SharpConsoleUI demo"
herdr pane run wB:pH 'cd C:/src/git/.herdr/worktrees/teach-GameEngineAdapter/prototype-126-sharpconsoleui/prototypes/ui-element-samples/sharpconsoleui; dotnet TerminalRunner/bin/Release/net10.0/TerminalRunner.dll'
herdr pane send-keys wB:pH l l j j
herdr pane send-keys wB:pH h k
herdr pane send-keys wB:pH f5
herdr pane send-keys wB:pH f6 f4
herdr pane send-keys wB:pH f2
herdr pane send-keys wB:pH tab enter
herdr pane send-keys wB:pH f3
herdr pane send-keys wB:pH tab enter
herdr pane send-keys wB:pH f10
herdr pane run wB:pH 'Write-Output VERIFIED_SHELL_REUSE'
herdr pane read wB:pH --source visible --lines 65
```

Reads were redirected into `evidence/terminal-*.txt`, with 1–4 second delays between steps.
Separate fresh launch: Tab, Tab, Down×7, Tab; native focus reached checkbox/button/list, and panel scrolled.
Raw mouse sent via `pane send-text`: SGR `ESC[<65;80;20M` (wheel down), then
`ESC[<0;54;22M ESC[<0;54;22m` (click/release). Wheel changed Y=4 to 5;
click moved focus to the panel, not Beta. List-edge run after that click targeted the panel, so it is NOT RUN.
No assertion that the Terminal.Gui exception sequence is solved.

Final normal exit and shell reuse were captured, then the same DLL was relaunched for user feedback.
See FINDINGS for the four explicit pain-point comparisons and limitations. No commit, push, PR,
GitHub edits, production contract changes or GameEngineAdapter submodule changes.
