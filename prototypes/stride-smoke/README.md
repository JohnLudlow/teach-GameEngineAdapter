# Stride net10 compatibility smoke

A retained, standalone Windows prototype that maps a small set of existing rendering DTOs to a Stride scene. It is not a
production adapter or the same game as the MonoGame sample or UI prototype. Those samples have different purposes; this
is not a shared-game comparison.

## Read order and architecture

1. `Program.cs`: owns and disposes `Game`, schedules scene initialization after the graphics device exists, runs the
   blocking window loop, and records 180 scheduler ticks.
2. `SmokeScene.cs`: installs the compositor, connects the perspective camera to its slot, and adds ambient light and one
   cube. Camera pose is supplied by the host because the DTO has no pose.
3. `SmokeMeshMapper.cs`: validates the narrow supported DTO shape, generates cube geometry and a Lambert material, and
   maps the transform. Stride-specific colour values and assumed rotation conventions are explicitly experimental.
4. `StrideSmoke.csproj`: pins Stride 4.4.3, includes the shader compiler as build-only assets, and links four existing
   contract files read-only. This project is outside the production solution.
5. `EVIDENCE.md`: original investigation plus current review limitations. `VISUAL-EVIDENCE.md` indexes retained media.

The extraction changes structure only: scene contents, initialization order, validation messages, constants, resource
lifetime and exit options are unchanged. The engine is disposed after its run loop returns. There is no per-frame mesh
submission or persistent-entity reconciliation implementation.

## Build and run

Use Windows with a graphics-capable desktop and .NET SDK 10.0.405 (pinned by local `global.json`). From this directory:

```powershell
dotnet build -c Release
dotnet run -c Release --no-build
# Retain the scene window after the 180-tick smoke:
dotnet run -c Release --no-build -- --interactive
```

Expected scene: blue background and a green cube viewed from above and to the side. Ambient-only lighting makes the
faces equally green, so the cube appears as a flat silhouette. Post effects are off.

Default mode requests exit after 180 scheduler ticks, writes `runtime-evidence.txt` next to the executable, then prints
it after the window loop returns. `--interactive` retains the static scene until the window is closed. There are no
gameplay controls or other defined options. Unknown arguments are ignored. Closing before initialization/evidence
writing completes is not a supported successful smoke check.

`Capture.ps1` launches the Release executable interactively, locates its window, attempts a DPI-aware screenshot to
`scene.png`, and closes its launched process. It overwrites the existing screenshot; do not run it if preserving
historical evidence. It has not been rerun after this refactor.

## Retained screenshot and recording

![Historical Stride window: green cube silhouette on a blue background](scene.png)

[Open the full screenshot](scene.png). This is historical **pre-refactor** window evidence, not confirmation of the
current runtime. [Visual evidence provenance](VISUAL-EVIDENCE.md) records that distinction. No video or GIF is bundled
yet.

For user recording, the `--interactive` command above is intended to keep the static scene open until window close.
Post-refactor runtime attempts timed out, so verify that the scene actually appears before recording. `Capture.ps1`
overwrites `scene.png`; preserve this image and save new captures with distinct names. Index supplied issue-attachment
URLs in `VISUAL-EVIDENCE.md`, including the source and command used.

## What this proves

The historical run demonstrates Stride 4.4.3 package availability, net10 asset selection, shader compilation, and a
visible procedural mesh/material/camera mapping on one Windows machine. It does not prove a complete `IEngineAdapter`,
portable material conventions, imported assets, UI overlays, audio, advanced lighting, post-processing, cross-platform
support, or parity with another prototype.

Relevant issues: [#4](https://github.com/JohnLudlow/GameEngineAdapter/issues/4) adapter delivery;
[#71](https://github.com/JohnLudlow/GameEngineAdapter/issues/71) package/runtime compatibility;
[#72](https://github.com/JohnLudlow/GameEngineAdapter/issues/72) DTO adequacy;
[#78](https://github.com/JohnLudlow/GameEngineAdapter/issues/78) unresolved provider decisions, dependent on #72
and #76/#20 audio. No issue status is implied by this sample.

## Current validation limits

After extraction, `dotnet build -c Release` reports success: 0 errors, 17 warnings, 3m29.69s; shader builder reports 825
up-to-date steps and no failures. Existing dependency vulnerability and default GameSettings warnings remain.

The combined build/run tool call timed out at 240 seconds; the build log confirms build success, but
`review-runtime.log` remained empty. A separate `dotnet run -c Release --no-build` timed out at 120 seconds with an
empty `review-runtime-rerun.log`. No further GUI retries were made. Current runtime behavior preservation is therefore
not verified; historical screenshot/tick evidence must not be attributed to the refactored source. No automated test
suite exists in this prototype.
