# Evidence: #127

Work began **2026-12-10 23:06 UTC**; representative build and terminal checks completed around **23:20 UTC**, well inside the two-hour cap.
Windows 10.0.26300 / win-x64, .NET SDK 10.0.405, runtime 10.0.16. Herdr terminal pane `wB:pG`, tab `wB:tE`,
host layout 187×64; corrected fixed Canvas 100×36. Font and exact physical cell dimensions were not measured.

## Preflight

Read-only issue commands:

```sh
gh issue view 127 --repo JohnLudlow/GameEngineAdapter
gh issue view 97 --repo JohnLudlow/GameEngineAdapter
```

Existing comparison source: `../terminal.gui/FINDINGS.md` (Terminal.Gui 2.6.0).

```sh
curl -fsSL https://api.nuget.org/v3-flatcontainer/jumbee.console/index.json
dotnet --info
dotnet restore Runner
dotnet list Runner package --include-transitive
```

Retained `sdk.txt`, `restore.txt`, `packages.txt`, both `.nuspec`s, downloaded `.nupkg`s and
`package-hashes.txt` pin the inputs. Runner `packages.lock.json` pins NuGet content hashes.
Jumbee **0.2.1** → NTokenizers **6.1.1**, both MIT. Package archive lists nine bundled third-party DLLs;
`THIRD-PARTY-NOTICES.TXT` preserves component licence text and additional demo/data notices.
The repository source snapshot commit is `2a8ed4c67177771855fa4314036e6d7adb91b49b`.
`source-tree.json`, `Canvas.cs`, `CanvasShapes.cs`, `CanvasSymbols.cs`, `UI.cs`, `CanvasExample.cs`,
`api.xml`, `package-readme.md` and the upstream control index `evidence/README.md` preserve source references.
No alternate package was used. No licence clearance or vulnerability audit is implied.

## Real-terminal results (observed through Herdr snapshots)

| Requirement | Status | Inputs / evidence / observation |
| --- | --- | --- |
| D1 filled/outline shapes | Pass with glue | `terminal-final-shapes.txt`, `final-shapes.ansi`: rectangles, circles, triangles identifiable; filled upper row and outline lower row; rotation visible across captures. Native circle outline, lines and point rasterization. |
| D2 pan/zoom/aspect | Pass under assumed aspect | N, Right, +; `final-camera.txt` versus `final-panzoom.txt`: circle enlarges and anchor shifts; proportions use assumed 2:1 cells, not detected metrics. |
| D3 clipping and figure order | Pass for figures; gap for mixed text | N to scene 3; `final-order.ansi`: orange figure visible at left edge despite partial offscreen extent, blue later triangle wins over green rectangle at overlap. `Canvas.Print` always-on-top semantics fail general mixed text/shape ordering (source evidence, not runtime regression test). |
| D4 fallback | Pass for forced mode only | N then F; `final-fallback.txt`: ASCII `#`, monochrome and `World anchor: caf? ? ?`. True limited palette, automatic capability detection and palette approximation not run. |
| D5 fixed text | Pass for fixed glyph-size representative; Unicode gap | Compare camera/panzoom captures: world anchor moves without glyph scaling; footer remains screen anchored. `界` visible but width/grapheme correctness not certified; surrogate emoji support not advertised. |
| D6 cost and cleanup | Pass as measured prototype | `final-exit.txt`: 276 updates, mean glue 44.534 ms, max 198.201 ms, Canvas 100×36, final rolling write 0.110 ms, latency 12.541 ms. `JUMBEE_SHELL_USABLE` printed after normal Q exit. No renderer-only benchmark or equal-workload comparison. |
| C1 cheap controls | Partial runtime; source matrix complete | `controls-terminal.txt` shows Count: 1 after Enter; `controls-exit.txt` records `CONTROLS_EXIT count=1`. Other controls classified in FINDINGS from packaged API/source; not run. |

Capture procedure (IDs came from `herdr tab create`, not predicted):

```sh
herdr tab create --workspace wB --cwd <this-worktree> --label 'Jumbee graphics demo' --no-focus
herdr pane run wB:pG 'dotnet run --project Runner -c Release --no-build'
herdr pane read wB:pG --source visible --lines 64 --format ansi
herdr pane send-keys wB:pG n
herdr pane send-keys wB:pG right +
herdr pane send-keys wB:pG n
herdr pane send-keys wB:pG n f
herdr pane send-keys wB:pG q
herdr pane run wB:pG 'Write-Output JUMBEE_SHELL_USABLE'
```

Initial `terminal-*` captures (other than `terminal-final-shapes.txt`) used reversed positional Grid arguments
and are superseded by `final-*`; one intermediate exit measured 36×100. Those logs remain to avoid hiding errors.
A stray Ctrl+Q at the shell contaminated the first `echo` command; clean `Write-Output` subsequently verified shell reuse.
The demo was restarted after checks and remains running; the user can exit with Q/Esc.

## Terminal-free scene checks

```sh
dotnet run --project SceneChecks -c Release
dotnet build Runner -c Release
dotnet restore Runner --locked-mode
```

`scene-checks.txt`: seven successful named checks, exit 0. `build.txt`: Release build, zero warnings/errors.
These checks do **not** instantiate Jumbee or assert native terminal pixels, colour, input, timing or cleanup.

| Requirement | Evidence |
| --- | --- |
| Interior/exterior geometry | `PolygonInteriorAndExterior`, `FillKeepsOnlyInteriorSamples` |
| Rotation and representatives | `QuarterTurnPreservesLength`, `ShapesHaveFillAndOutlinePairs` |
| Aspect/zoom math | `AspectAndZoomSpans` |
| Visible text fallback | `VisibleRuneFallback` |
| Submission sequence and partially offscreen fixture | `SubmissionOrderScene` |

Active LSP probe of all three C# source files was inconclusive: csharp-ls did not find a project root.
Do not interpret its zero returned findings as a clean result. The actual project build is the compiler evidence.

## Readability follow-up validation (2026-12-11)

Structural changes only: runner entry/routing, `Demo`, `ControlsDemo`, `ApiInventory`; named scene builders
and explanatory comments. No package/project/contract changes. All files remain in this sample directory.

- `dotnet build Runner -c Release`: **passed**, zero warnings/errors, 44.91 s;
  retained output `evidence/readability/build.txt`.
- The chained build → `dotnet run --project SceneChecks -c Release` → API inventory invocation hit its
  **120-second tool timeout** after the successful build. `evidence/readability/scene-checks.txt` was empty
  at inspection. No current checks-pass or fresh API-output claim follows from that attempt.
- One final bounded attempt, `dotnet run --project SceneChecks -c Release --no-restore`, also hit a
  **25-second timeout**; log target `evidence/readability/scene-checks-bounded.txt`. No indefinite retries.
- `git diff --check` returned no findings; these sample files are untracked, so that command does not prove
  their whitespace quality. No new post-refactor terminal run/capture or LSP-clean claim was made.
- The seven successful checks in `evidence/scene-checks.txt` are **original-run evidence**, not a fresh
  post-refactor pass. A green build alone cannot prove all rendering behavior is unchanged.

User observation (not independently timed): rendering cool; no UI demonstrated; several seconds per frame
inside Herdr, much faster outside. No library regression or terminal/root-cause inference was made.
See FINDINGS for source-backed native-control verification and the explicitly untested SharpConsoleUI
composition hypothesis. `evidence/VISUAL-INDEX.md` inventories local text/ANSI captures; no local screenshots
or videos were found under `prototypes/`, and none were fabricated or uploaded.

## Not run

Mouse drag/wheel, resizing, automatic glyph/font capability detection, real limited-colour terminal,
wide-grapheme/combining/emoji correctness, exhaustive clipping boundaries, mixed-space text-order regression,
renderer-only performance benchmark, full V1–V6 lifecycle/state/focus/control conformance and production integration.
All edits and artifacts remain in this prototype directory. No commit/push/PR, GitHub edits or submodule edits.
