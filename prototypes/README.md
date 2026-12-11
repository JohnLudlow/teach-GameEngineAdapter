# Retained adapter experiments

These are teaching and evaluation samples, not production adapters. Keep their source and evidence even when the
implementation is disposable. New readability changes and the four newly collected samples are uncommitted pending user
review.

## Start here

| Sample | What it demonstrates | Start reading |
| --- | --- | --- |
| [Terminal.Gui](ui-element-samples/terminal.gui/README.md) | Historical V1–V6 control/model experiment | Model, headless scenarios, then native runner |
| [SharpConsoleUI](ui-element-samples/sharpconsoleui/README.md) | Same model with another native control library | Sample README and runner composition |
| [Jumbee.Console](ui-element-samples/jumbee.console/README.md) | Graphics scenes and a separate small native-controls demo | Scene descriptions, canvas mapping, then runner |
| [MonoGame](monogame-single-material/README.md) | One-sprite BasicEffect draw and pixel verification | Entrypoint, game lifecycle, then pixel verification |
| [Stride](stride-smoke/README.md) | Engine startup and a restricted mesh/scene translation | Entrypoint, scene composition, then mesh mapping |

Each README owns its exact SDK, dependencies, commands and limitations. Samples stay outside the production solution.
Initialize the `GameEngineAdapter` submodule at the recorded revision where required; do not copy production DTO
definitions into a sample to hide missing dependencies. Do not copy generated `bin/` or `obj/` outputs into Git.

**These are not equivalent game implementations.** SharpConsoleUI ports the Terminal.Gui control scenario. Jumbee
focuses on graphics. MonoGame intentionally saves a checked red-rectangle image and exits after one draw; that brief
window is not a playable demo. Stride tests a different scene. None proves cross-backend game parity.

## Visual evidence

Keep searchable commands/results beside the actual media. A terminal text/ANSI capture is a log, not a screenshot or a
video. No video is claimed for these experiments.

Existing graphical evidence:

- [MonoGame render-target PNG](monogame-single-material/artifacts/single-material.png): checked output, not a
  desktop-window screenshot; embedded in its README.
- [Stride window screenshot](stride-smoke/scene.png): historical pre-refactor capture, embedded in its README; consult
  its evidence record for provenance.
- Terminal samples: see their evidence indexes for text/ANSI captures and any later media.

For each new screenshot or short clip, record scenario/inputs, expected and actual behaviour, host (Herdr or
standalone), terminal/window dimensions, package/SDK versions, command and source revision or file hashes. Capture only
the app, not unrelated desktop content. Motion, focus/input and responsiveness need interactive evidence; a still image
cannot establish them. Keep headless checks and user observations separate.

Attach media directly to the owning issue's comment in the GitHub browser, then record the generated attachment URL in
the sample evidence index. Attachment publication is **pending**: the available CLI API does not create GitHub browser
attachment URLs. Do not publish broken links to uncommitted repository files or create remote image-hosting commits
before review.

## Issue records

- [TUI map #49](https://github.com/JohnLudlow/GameEngineAdapter/issues/49)
- [SharpConsoleUI #126](https://github.com/JohnLudlow/GameEngineAdapter/issues/126)
- [Jumbee.Console #127](https://github.com/JohnLudlow/GameEngineAdapter/issues/127)
- [MonoGame material slice #66](https://github.com/JohnLudlow/GameEngineAdapter/issues/66)
- [Stride compatibility #71](https://github.com/JohnLudlow/GameEngineAdapter/issues/71)
- [Jumbee native UI + scene #128](https://github.com/JohnLudlow/GameEngineAdapter/issues/128): in progress separately
  from the historical graphics sample; same canonical UI model/scenarios.
- [SharpConsoleUI + Jumbee #129](https://github.com/JohnLudlow/GameEngineAdapter/issues/129): compatibility experiment
  in progress; integration is not assumed to work.
- [Shared realtime 4X-style proof #130](https://github.com/JohnLudlow/GameEngineAdapter/issues/130): staged next
  experiment.
- [Planned Herdr slowdown investigation](https://github.com/JohnLudlow/GameEngineAdapter/issues/124#issuecomment-7630522399).

The agreed direction is one engine-neutral realtime simulation/client across backend hosts: pause, 1x/2x/4x speed,
selectable moving units and a small inspector/log/modal UI. Start with generated 2D shapes; add 3D later only on capable
engines. Simulation speed must not throttle UI/input. The two terminal experiments run first while graphical lanes
remain independently scoped. This is not a full 4X game or approval to promote the smoke tests to production.

Project [11](https://github.com/users/JohnLudlow/projects/11) is user-supplied context for the broader vision. Its board
contents have not been reviewed because the current CLI token lacks `read:project`. No scope refresh was attempted. No
combined terminal stack is selected, and the maps' remaining production contract/delivery decisions remain open.
