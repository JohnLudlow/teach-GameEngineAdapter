# Stride: net10 scene smoke runs on Windows

## Readability review follow-up

Source is now split into `Program.cs` (game lifetime), `SmokeScene.cs` (scene/camera setup), and `SmokeMeshMapper.cs` (restricted DTO mapping). No deliberate behavior or contract changes. See `README.md` for read order, commands and options; `VISUAL-EVIDENCE.md` for media provenance.

Post-extraction build: `dotnet build -c Release` reports success, 0 errors, 17 warnings, elapsed 3m29.69s (`review-build.log`); shader builder reports 825 up-to-date steps, no failures.
The combined build/run tool call timed out after 240 seconds. Build completed, but the subsequent runtime produced no output (`review-runtime.log`). A separate `dotnet run -c Release --no-build` timed out after 120 seconds, also without output (`review-runtime-rerun.log`). Further GUI retries stopped at the parent's request. Runtime equivalence is unverified. No new capture was made.

Everything below describes the **historical pre-refactor smoke**, not a successful runtime check of current source. `scene.png` retains that original provenance.

## Isolation and result

Worktree: `C:/src/git/gh/JohnLudlow/teach-stride-smoke`, branch `ai/stride-net10-smoke`.
Teaching base: `2778ca2c5cfe3f06a3ec834e8412cc0f3803703f`.
Submodule: `17f2fadc7e284ccd38ad18320efb973096cf4d9b` (unchanged).
No production solution, contract, MonoGame or TUI source changes. No commits or GitHub edits.

`Stride.Engine` and `Stride.AssetCompiler` 4.4.3 restore from NuGet.org.
Resolved Engine compile asset: `lib/net10.0/Stride.Engine.dll`.
SDK is pinned locally to 10.0.405; runtime reports 10.0.16.
This demonstrates this package/Windows combination, not all platforms or complete adapter compatibility.

## Checks

Run from this directory:

```text
dotnet build -c Release
dotnet run -c Release --no-build
powershell -NoProfile -ExecutionPolicy Bypass -File ./Capture.ps1
```

Release build passed: shader asset builder reports 825 succeeded, 0 failed.
Runtime passed, exit 0:

```text
Scene initialized; runtime=10.0.16; Stride=4.4.0.0; entities=3
Completed 180 frame scheduler ticks.
```

`scene.png` was inspected: full scene window, green cube silhouette against blue background.
Ambient-only lighting does not distinguish the cube faces; this is not advanced lighting evidence.
`Capture.ps1` launches and closes its own interactive smoke, without Herdr focus commands.
Logs: `build-release.log`, `runtime.log`; runtime evidence also under `bin/Release/net10.0/win-x64/runtime-evidence.txt`.

Failed checks: initial Debug build hit CS2012 (DLL locked by .NET Host PID 12772).
The process was gone when inspected; no shared process was killed. Release was the successful follow-up.
Initial screen capture selected the console and cropped the scene; title-prefix lookup and DPI-aware capture corrected it.
One exact-title capture attempt failed because the live title did not match exactly.
LSP probe did not confirm either changed source file clean; PowerShell analyzer/server unavailable, C# probe inconclusive.
Compilation and actual PowerShell execution are the available verification.
Restore retains NU1902/NU1903 warnings for ImageSharp 3.1.12 and Pkcs 8.0.1, plus default GameSettings warning.
These must be resolved/reviewed before production adoption; audit was not disabled.
Not checked: audio, UI overlays, post-processing, imported asset pipeline, full IEngineAdapter/provider implementation, other operating systems.

## Contract findings for #72

The original DTO files are linked read-only into this standalone project.
`MeshDrawDto` can place a procedural cube via asset-ID lookup, transform and material mapping.
The smoke rejects nonzero layers, other asset/shader IDs, textures and unrecognized uniforms explicitly.
This proves a narrow mapping, not adequacy for arbitrary Stride scenes.

- `CameraDescriptor` maps perspective/FOV/aspect/clip settings, but has no pose or view matrix. The host supplies camera position and rotation.
- `TransformDto` documents neither angle units nor rotation order. The smoke assumes radians and yaw/pitch/roll; that assumption is not an approved shared convention.
- `MaterialDto.Uniforms` accepts `object`; the smoke uses Stride `Color4`. This is intentionally nonportable evidence of an unresolved typed-uniform convention, not a proposed consumer contract.
- TextureSlots supplies integers without texture identities or named shader bindings. No texture behavior was invented.
- Frame submission lacks stable entity identity in the mesh DTO. Persistent Stride entities will need an explicit lifecycle policy or a transient/pool strategy.

## Current blocker and next slice

#4 requires all Phase 1 contracts plus scene/material, overlay, lighting/post-processing and audio delivery; this smoke completes none of its acceptance checkboxes.
#71 now has local package/TFM/build/runtime evidence, but no issue status was changed.
#78 remains dependent on #72 contract adequacy and #76/#20 audio outcome. UI pass choice, capability exposure and audio disposition are still unapproved.

Smallest independent next slice: add directional light and two contrasting mesh instances, then exercise camera movement and repeated frame submission in an isolated provider shim. Capture scene changes and reject unsupported uniforms deterministically. Use the results to narrow #72 to camera-pose ownership, transform conventions, typed material/texture bindings and entity lifetime; do not modify shared contracts without a decision.

Source for engine-only scene/bootstrap and build-only AssetCompiler reference:
https://github.com/stride3d/stride-community-toolkit/tree/main/examples/code-only/E01_3D_BasicScene_EngineOnly
Package source: https://api.nuget.org/v3-flatcontainer/stride.engine/index.json
