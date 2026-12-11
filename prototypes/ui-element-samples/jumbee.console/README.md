# Jumbee.Console graphics prototype (#127)

Runnable, throwaway comparison sample for #97. No production references or submodule changes.

## Run

From this directory (the local `global.json` matters):

```sh
dotnet restore Runner --locked-mode
dotnet run --project Runner -c Release
dotnet run --project Runner -c Release -- --ascii
dotnet run --project Runner -c Release -- --controls
dotnet run --project SceneChecks -c Release
```

SDK **10.0.405**, target **net10.0**, Jumbee.Console **0.2.1** exactly, NTokenizers **6.1.1** locked. The original
graphics session was left in Herdr tab **Jumbee graphics — ready** (`wB:tE`, pane `wB:pG`). The readability follow-up
rebuilt the source but did not restart or revalidate that live session. To see native UI rather than graphics, run
**`--controls`** separately: it contains an interactive button and label.

- **N** or **Ctrl+N**: cycle shapes → camera/aspect → clipping/order → text/fallback.
- **Arrows**, **+/-**: native Canvas pan/zoom. Drag and wheel are advertised natively but were not tested.
- **F** or **Ctrl+P**: force ASCII `#` markers, monochrome, and visible `?` text replacements.
- **R** or **Ctrl+F12**: reset camera. **Q**, **Esc**, or **Ctrl+Q**: exit.
- Shapes rotate automatically at a nominal 100 ms update interval. The footer reports measured glue and native
  write/latency costs.
- `--controls`: native label and button; Enter increments the counter, Esc exits.

The scene description and checks contain no Jumbee types. The runner owns all library calls. Canvas uses bottom-left
world coordinates. The fixed 100×36 scene assumes cell height/width = 2; this is configurable in source, not font
measurement. Camera bounds implement proportion compensation. World label anchors move with zoom; glyphs do not scale.
The footer anchor is recomputed in viewport space.

## Retained captures and user recording

No screenshot image or video was retained for this graphics sample. The existing
[shape capture](evidence/final-shapes.ansi), [camera capture](evidence/final-camera.txt) and
[controls capture](evidence/controls-terminal.txt) are ANSI/text records, **not screenshots**. The
[visual evidence index](evidence/VISUAL-INDEX.md) records the current inventory.

Run the graphics or `--controls` command above to record a short clip; normal sessions remain open until exit. Include
the host (Herdr or standalone) and dimensions so a slow Herdr clip is not presented as a general performance result.
User-supplied video/GIF attachment URLs belong in the evidence index with the scenario and source provenance.

The same-client native UI experiment is tracked separately in
[#128](https://github.com/JohnLudlow/GameEngineAdapter/issues/128); combined SharpConsoleUI composition is
[#129](https://github.com/JohnLudlow/GameEngineAdapter/issues/129). Those demos are in progress and are not features of
this historical graphics sample.

## Read order and architecture

1. This README: commands and controls. The default launch is a graphics demo, not a control gallery.
2. `Scene.cs`: package-free figure data, polygon generation/fill, camera math and fallback policy.
3. `Runner/Program.cs`: argument routing, hotkeys and terminal-session entry/exit.
4. `Runner/Demo.cs`: retained Canvas translation, per-figure layers, labels and glue timing.
5. `Runner/ControlsDemo.cs`: separate native button/label smoke demo; `Runner/ApiInventory.cs`: exported API report.
6. `SceneChecks/Program.cs`: existing terminal-free checks; these do not test native rendering or UI input.
7. [FINDINGS](FINDINGS.md), [EVIDENCE](EVIDENCE.md), and [visual evidence index](evidence/VISUAL-INDEX.md).

Jumbee owns the terminal session, input dispatch, frame output and cursor lifecycle. The runner translates the small
scene description; it is not a production adapter. The follow-up split preserves scene values, sampling, update
interval, argument precedence, controls and output strings. It does not optimize the renderer.

## Limitations and user feedback

Triangles and fills use allocation-heavy glue. Layering is cell-granular, labels always overlay shapes, and
Unicode/grapheme correctness is not established. ASCII mode is forced policy, not capability detection. Native
interactive controls exist in the package, but only the separate button/label sample was exercised.

In follow-up feedback, the user described rendering as cool, said no UI was demonstrated, and reported several seconds
per frame inside Herdr but much faster rendering outside. This is an attributed observation, not a reproduced benchmark
or evidence of a library regression/root cause. Earlier telemetry is not a rebuttal.

SharpConsoleUI composition is an **untested hypothesis**, not an implementation or recommendation. Two full terminal
loops could contend for input, cursor state, alternate screen and frame writes. A combined experiment would first need
one explicit owner and an embedding/event/output bridge; none is implemented or verified here.

The follow-up Release runner build passed. Fresh scene-check attempts timed out; see the dated validation section in
EVIDENCE rather than treating the original checks as current execution evidence.
