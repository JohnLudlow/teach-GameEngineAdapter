# Evidence: native UI + viewport (#128)

Started 2026-12-11 18:22 UTC; representative implementation/checks completed around 18:43 UTC,
inside the initial two-hour cap. Tracking: https://github.com/JohnLudlow/GameEngineAdapter/issues/128.
No GitHub writes. All new output is under this directory; old graphics/baseline/main-checkout snapshots untouched.

## Reproduction and preflight

From `prototypes/ui-element-samples/jumbee-ui/`:

```sh
dotnet --info
dotnet restore TerminalRunner --locked-mode
dotnet list TerminalRunner package --include-transitive
dotnet build TerminalRunner -c Release
dotnet run --project HeadlessSelfCheck -c Release
dotnet run --project TerminalRunner -c Release --no-build
dotnet run --project TerminalRunner -c Release --no-build -- --smoke
```

SDK **10.0.405**, net10.0, Windows win-x64 (`evidence/sdk.txt`). Jumbee.Console **[0.2.1]**, transitive
NTokenizers **6.1.1**, local project reference UiModel. `TerminalRunner/packages.lock.json` locks package content.
`evidence/packages.txt`, `restore-locked.txt`, `build.txt`, `build-final.txt` are actual command output.
Final implementation build returned 0 with zero warnings/errors. A subsequent explicit
`dotnet build TerminalRunner -c Release --no-restore` also returned 0 with zero warnings/errors
(`evidence/build-confirm.txt`, 6.04 seconds), confirming the source despite the LSP discrepancy below.

Preflight reuses the pinned package investigation from sibling `jumbee.console`, not new version discovery.
Copied files `jumbee.nuspec`, `ntokenizers.nuspec`, `package-hashes.txt`, `THIRD-PARTY-NOTICES.TXT` under
`evidence/` originated from that sample's actual 0.2.1 / 6.1.1 archives. NuSpec repository commit:
`2a8ed4c67177771855fa4314036e6d7adb91b49b`. Both NuGet packages declare MIT; Jumbee bundles additional DLLs
and licences (including 0BSD), so graph package count alone understates bundled code. Preserve notices.
No package upgrade/substitution, security audit or legal clearance was performed.

Pinned source copies in `evidence/source/` were fetched from:
`https://raw.githubusercontent.com/allisterb/Jumbee.Console/2a8ed4c67177771855fa4314036e6d7adb91b49b/`
with paths `src/Jumbee.Console/Layouts/{Grid,Boundary}.cs`, `Layouts/TabPanel/TabPanel.cs`,
`Controls/{ToggleButton,Dialog,ProgressBar}.cs`, `IFocusable.cs`, `CompositeControl.cs`.

## Canonical model and terminal-free checks

`UiModel` (four files) and `HeadlessSelfCheck` (two files) were copied unchanged from `../terminal.gui/`.
Node byte comparisons and SHA256 hashes are in `evidence/canonical-copy-sha256.txt`.
The attempted Python comparison could not run because Python was unavailable; Node then performed the comparison.

`evidence/model-checks.txt`: **SUMMARY: pass=18 fail=0 not-run=9**, **HEADLESS RESULT: PASS**.
This is the existing canonical suite, not a rewritten package-specific test suite. Its named CHECK sections
provide individual expectations and results. The nine not-run checks explicitly require terminal observation.
No viewport pixels, native input, shell cleanup or frame rate are proven by the model suite.

## Real terminal (Herdr, no-focus)

Created tab `wB:tG`, pane `wB:pJ` from returned CLI IDs:

```sh
herdr tab create --workspace wB --cwd <worktree>/prototypes/ui-element-samples/jumbee-ui --label 'Jumbee native UI — building' --no-focus
herdr pane run wB:pJ 'dotnet run --project TerminalRunner -c Release --no-build'
herdr pane read wB:pJ --source visible --lines 40 --format ansi
```

Final tab label: **Jumbee native UI #128 — ready**. Left panel + right Canvas are native children of the
same Grid/UI session. Normal mode was restarted and left running. No automatic exit in normal mode.

| Observation | Evidence | Inputs / result |
| --- | --- | --- |
| Composed native widgets + animated viewport | `final-ui-viewport.ansi` | Actual rendered cell/colour snapshot; no independent screen output loop |
| Action activation | `native-input.txt` | Enter: User Activate btnAction |
| Native list selection | `final-native-list-observed.txt` | Shift+Tab then Down: Alpha→Beta; focus=listItems |
| Native checkbox | `final-native-checkbox-observed.txt` | Tab then Space: Checked→Unchecked; focus=checkEnabled |
| Content/state and non-modal | `final-content-side.txt` | C B N: rev2 text, selection=1 preserved, tabBeta, Non-modal OPEN |
| Modal blocking | `final-modal.ansi`, `final-modal-blocked.txt` | M then A: native dialog visible; User Blocked a, underlying shortcut prevented by adapter |
| Modal recovery | `final-modal-restored.txt` | Escape: panelModal closes, saved tabBeta model focus restored |
| Vertical scroll | `final-scroll.txt` | J repeated: native viewport moves and BOTTOM-ROW target is visible; canonical Y=18 |
| Programmatic check | `programmatic-check.txt`, smoke JSON | P: programmatic Mixed→Checked; Mixed label is glue, binary checkbox remains native |
| Idle progress/animation | Multiple tick/frame counts across captures | No-input counters increase; native indeterminate spinner is enabled in final build; smoothness not measured |
| Exit/shell reuse | `final-exit.txt` | Q then `Write-Output JUMBEE_UI_SHELL_USABLE`: marker printed after normal exit |

Early `final-native-list.txt` / `final-native-checkbox.txt` captured startup shell text before the UI settled,
not the intended input state. They are retained but superseded by `*-observed.txt`. Older unprefixed snapshots
precede compact checkbox text, explicit cross-group Tab glue and spinner/bottom-target layout corrections.
These are not package regression claims. Native modal centers on the host terminal, not the fixed app grid.

## Explicit bounded automation

`--smoke` scripts 65 viewport callback pulses (nominal 13 seconds, actual shell duration 24.7 seconds in this
run), then UI.Stop; it is not enabled by default. `ScenarioAutomation.cs` drives adapter/model calls on the
same dispatcher: selection, Mixed→Checked, content, tab, side, modal, blocked action, close and scroll.
`evidence/smoke-notifications.json`, `smoke-summary.txt`, `smoke-exit.txt` preserve the result.
The `User` origin tags in this script are simulated user-origin model calls, **not real terminal keystrokes**.
It is a smoke trace, not an assertion suite or measurement of native mouse behavior.

Normal-session final telemetry: 463 viewport frames, mean glue 0.120 ms, library rolling write 5.760 ms,
latency 17.020 ms. Smoke: 66 frames, glue 0.470 ms, write 28.586 ms, latency 94.883 ms.
Counters do not imply target throughput, simulation-time correctness or end-to-end user-perceived latency.
No Herdr root-cause investigation was attempted.

## Diagnostics and limits

Active LSP check of four runner files returned 92 diagnostics, including missing Jumbee references and a
syntax diagnostic inconsistent with the compiler build. Do not call LSP clean; SDK build/runtime are the
available successful evidence. No configuration/package changes were made to suppress these diagnostics.
`git diff --check` had no output, but these files are untracked, so it is not an exhaustive whitespace check.

Unsupported/not-run: real horizontal viewport mapping; native tri-state; dynamic hiding of side region;
mouse/wheel model synchronization; fallback/empty native focus recovery; resize; transparent graphics HUD;
load/performance comparability; 4X gameplay/3D. No standalone headless native-scene assertion suite was added.
See FINDINGS for the honest native/glue matrix and game-vs-tooling assessment.

## Local visual evidence

No actual screenshot/video/GIF files were found or created in this sample. The `.ansi` files above are
local terminal cell/colour snapshots, **not image screenshots or video**. `evidence/VISUAL-INDEX.md` is the index.
The user may record interesting videos/GIFs; no fabricated media, uploads or GitHub edits were made.
