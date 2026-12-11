# Findings: Jumbee.Console 0.2.1

## Result for #118

Worth considering as a graphics-capable TUI, but not a direct implementation of #97.
Real Canvas drawing works. General fills and triangles need glue; Unicode text width and mixed text/shape
submission order are material gaps. This is not final acceptance or production conformance.

Compared with the existing Terminal.Gui findings, Jumbee provides a native retained sub-cell Canvas with
camera interaction, clipping, markers and damage tracking. Terminal.Gui's sample concentrated on V1–V6
controls and demonstrated more lifecycle/focus behaviour. This sample does **not** reproduce those tests,
and the two libraries have not been benchmarked on equal workloads.

## Graphics and integration cost

- Native `Circle`, `Rectangle` and `Line` are outlines. `FilledLine` is an area-chart primitive, not a general polygon fill.
- Native `IShape.Draw` is **internal**: external custom shape implementations cannot participate directly.
  Prototype triangles and rotated rectangles use edge `Line`s; fills use sampled polygon interiors submitted as `Points`.
  That glue is deliberately simple and allocation-heavy; it is not an optimized production rasterizer.
- Each figure starts a Canvas layer, preserving later-figure colour/glyph precedence at **cell** granularity.
  This is coarser than independent coloured subpixels within one character.
- `Canvas.Print` labels are always above every shape layer, irrespective of submission order. Therefore mixed
  text/shape painter order required by #97 is **not satisfied** by this API alone.
- Text occupies `char`-based cells. Upstream documentation explicitly warns against surrogate-pair emoji.
  BMP wide-character/grapheme correctness is not established; universal Unicode handling must not be advertised.
- Fixed-size labels and native camera manipulation worked in captured scenes. Aspect compensation assumes 2:1 cells;
  no actual terminal font metrics are detected. Mouse and resize behaviour remain untested.
- Forced ASCII and monochrome worked. This is explicit prototype policy, **not** automatic capability detection
  or verified nearest-palette colour approximation. True limited-colour hardware was not exercised.
- Corrected 100×36 run: **276 updates**, **44.534 ms mean glue**, **198.201 ms maximum glue**;
  native final **0.110 ms average write**, **12.541 ms average latency**. The latter are library rolling telemetry,
  not end-to-end wall-clock totals. Glue timing includes scene generation/retained API calls and label construction,
  excludes asynchronous terminal rendering, and averages mixed scenes. No 60 fps or frame-budget claim is justified.

## Cheap control matrix

Native means an actual packaged API, not V1–V6 conformance. All sources refer to the package repository commit
`2a8ed4c67177771855fa4314036e6d7adb91b49b`; retained source/API evidence is in `evidence/`.

| Requested control | Classification | Package/source reference | Execution |
| --- | --- | --- | --- |
| Button | Native | `Button`, package README and Navigation guide | Enter increments counter; terminal capture |
| Label | Native | `TextLabel`, Text and Input guide | Count label updates in terminal |
| List | Native | `ListBox`, Lists and Data guide; exported API | Not run |
| Checkbox | Native | `Checkbox`, Selection Controls guide; exported API | Not run |
| Panel | Native | `ControlFrame`, `TextPanel`, `DockPanel`; control index | Not run as panel composition |
| Group | Needs glue | No exported `GroupBox`; layouts + titled `ControlFrame` | Group semantics not run |
| Tabs | Native | `TabPanel`, Layouts/Navigation guides; exported API | Not run |
| Progress | Native | `ProgressBar.IsIndeterminate`, Display Widgets guide; exported API | Not run |

No listed control was proven absent outright: the named GroupBox is absent, but composition provides a plausible group.
Modal blocking, focus recovery, scrolling, event-origin mapping, tab state and the full V1–V6 contract remain untested.

## Preflight and limits

NuGet graph contains one transitive package, but Jumbee also **bundles nine DLLs** (including Spectre.Console,
ConsoleGUI, ConsolePlot and VtNetCore). It is misleading to compare only transitive package counts with
Terminal.Gui's documented 27. Jumbee and NTokenizers declare MIT. Bundled notices include MIT, 0BSD and
other upstream/demo notices; retain the actual notice file rather than assume every bundled component is MIT.
NuGet dependencies were not substituted or upgraded. No vulnerabilities/security audit was performed.

Seven terminal-free checks passed, but they test only `Scene`, not the native Canvas renderer.
Active LSP diagnostics were inconclusive (project-root discovery); the actual Release build passed with zero
warnings/errors. Early captures with reversed positional Grid dimensions (36×100) are retained and superseded
by `final-*` captures after named arguments fixed it. The first low-density fill looked striped; sampling was
made denser, which increased measured cost. No timings from that earlier run are comparative evidence.

Normal exit and shell reuse succeeded. A pane zoom probe transiently changed focus; focus was immediately
returned to the calling tab. Creation, execution and subsequent captures stayed no-focus.

## Readability follow-up (2026-12-11)

User feedback: rendering was described as cool, no UI was demonstrated, and rendering reportedly took
several seconds per frame inside Herdr but was much faster outside. These are attributed observations;
no controlled reproduction, library-regression finding or root-cause attribution was made. Original glue
and library telemetry do not measure that perceived delay and do not invalidate the feedback.

The default demo is graphics-only. The separate `--controls` run previously exercised a native button and
label; this is not evidence that the user saw a UI gallery. Jumbee is **not rendering-only**: pinned package
source `Button.cs` exposes `Activated`, focus, click and Enter/Space handling; `Checkbox.cs` derives from
`ToggleButton`. The pinned control guide and exported API also identify native list, tabs and progress.
Follow-up source copies: `evidence/readability/Button.cs`, `Checkbox.cs`, `Navigation.md`, fetched from the
same package repository commit recorded above. This is source/API evidence, not fresh runtime validation.

SharpConsoleUI + Jumbee remains an untested composition hypothesis. Pinned Jumbee `UI.Start` owns the
console sink, alternate-screen entry, input source/thread and dispatcher; frame processing calls
`ConsoleManager.Draw` and cursor updates. `UI.Stop` drains output and restores input/alternate-screen state
(`evidence/UI.cs`). Independently starting two terminal UI frameworks could conflict over those resources.
A future test must specify a single terminal/input/cursor/frame owner and an actual embedding bridge.
SharpConsoleUI embedding APIs were not investigated or validated here; no combined stack was implemented.

Source was split into session routing, graphics rendering, controls demo and API inventory. Scene helpers
were formatted and scene construction extracted into named methods without changing numerical values,
loop order, sampling density, update interval, strings or argument precedence. No new tests or features.
Fresh runner build passed; current scene-check execution timed out (see EVIDENCE). Old captures and old
seven-pass result remain explicitly historical. Local visual inventory is `evidence/VISUAL-INDEX.md`.

## Handoff

For #118/#99/#123–#125: weigh the native canvas against the closed shape API, fill cost, cell-level layering,
text ordering and Unicode limitations. Keep final selection open. No GitHub write, commit, push or PR was made.
