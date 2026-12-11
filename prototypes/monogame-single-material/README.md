# MonoGame: single-material DesktopGL smoke

This standalone prototype proves that existing sprite/material DTOs can drive a caller-owned BasicEffect on DesktopGL.
It is not a full adapter or a playable demo. It stays outside the production solution and links three unchanged Core
source files. No content pipeline is needed: the white texture is generated in memory.

## Run, options and exit behavior

Requirements: .NET SDK supporting net10.0, .NET 10 runtime, NuGet access for the first restore, and a working desktop
OpenGL context. From this directory:

```sh
dotnet build -c Release
dotnet bin/Release/net10.0/MonoGameSmoke.dll
```

**The window closing immediately is intentional.** The default and only mode runs one draw, checks all pixels, saves a
PNG, prints PASS, then calls `Exit()` in `MaterialSmoke.Draw`. There is no timer, interactive mode, key binding, or
supported command-line option. Arguments are not parsed; passing `--interactive` does not keep it open. Nothing about
the refactor changes this behavior.

Exit code 0 means the pixel check and save/presentation calls completed. Exit code 1 means verification never completed
or an exception was caught; the exception is written to stderr. Read the log and exit code to distinguish the intended
close from a crash. PASS does not prove a person had time to see the window.

For a PowerShell log capture:

```powershell
dotnet bin/Release/net10.0/MonoGameSmoke.dll > local-runtime.log 2>&1
$LASTEXITCODE
```

Paths are relative to the process working directory. Running here overwrites `artifacts/single-material.png`; it does
not create a timestamped history.

## Architecture and suggested reading order

1. `Program.cs`: constructs/disposes the game, catches exceptions, returns exit code.
2. `MaterialSmoke.cs`: owns the graphics resources and lifecycle. `LoadContent` builds a white texture and BasicEffect.
   `Draw` renders, verifies, saves, presents, reports success, and exits, in that order. `UnloadContent` disposes
   resources in the original order.
3. `SingleMaterialExample.cs`: creates the SpriteDrawDto/MaterialDto values and applies DiffuseColor/Alpha/texture to
   the supplied BasicEffect. These are probe-local names/types, not a generic uniform dispatcher or shader lookup.
4. `SingleMaterialPixelCheck.cs`: reads back the render target and independently checks all 4096 pixels, including the
   black background and opaque alpha.
5. `MonoGameSmoke.csproj`: pins MonoGame DesktopGL 3.8.5, targets net10.0, and links MaterialDto, SpriteDrawDto and
   TransformDto from the unchanged submodule.

One Deferred SpriteBatch Begin/End block draws one material to a 64x64 target. The target is unbound before readback,
then saved and drawn to the backbuffer. The expected PNG is a 32x32 half-intensity red square at (16,16) on black. The
256x192 window stretches the whole image, so its central red shape is 128x96, not square. The PNG is the reliable
inspection artifact because the window closes.

## Retained image and video capture

![Verified MonoGame render target: dark red square on black](artifacts/single-material.png)

[Open the original PNG](artifacts/single-material.png). This is the verified render-target export, not a desktop-window
screenshot. The image is small because the checked target is 64×64 pixels.
[Capture provenance and hash](VISUAL-EVIDENCE.md) distinguish it from window output.

The current one-frame smoke is not suitable for recording an interactive clip: it exits intentionally. Use the PNG for
this experiment; the shared realtime proof in [#130](https://github.com/JohnLudlow/GameEngineAdapter/issues/130) will
remain open for interaction and recording. No video or GIF is bundled yet. Add any supplied attachment URL to
`VISUAL-EVIDENCE.md` with the source/command used rather than overwriting historical evidence.

## Validation and visual evidence

Before and after the structural split, the smoke passed on Windows 10.0.26300, SDK 11.0.101, MonoGame assembly 3.8.5.0,
Reach graphics profile.

- Original evidence: `build.log` (0 warnings/errors), `runtime.log` (PASS).
- After refactor: `refactor-build.log` (0 warnings/errors, build exit 0), `refactor-runtime.log` (same PASS),
  `refactor-runtime-exit.txt` (`exit=0`).
- Check: `SingleMaterial_TextureTransformColorAlpha`, all 4096 pixels verified.
- PNG SHA-256 is identical before/after; see [visual evidence index](VISUAL-EVIDENCE.md).
- LSP probes timed out on all four source files; IDE diagnostics are unconfirmed. The actual compiler and runtime checks
  succeeded.

The refactor extracts named files/methods only. Draw order, constants, effect settings, validation tolerance, output
paths/messages, disposal and exit stay unchanged. There is no separate unit-test project for this prototype; the
existing pixel smoke is the executable check, not a claim that the production test suite was run.

## Scope, blockers and next steps

Relevant issues: #6/#46 (MonoGame), #64 (caller-supplied Effect), #65 (uniform contract), #66 (single-material first
pass), #63/#67 (batching). BasicEffect properties are exercised, not generic Effect.Parameters dispatch. No shader-id
lookup convention or approved shared uniform/texture-slot contract is introduced. Only one material, one slot and one
sprite are covered. Audio, Gum/UI, input, mesh/text, performance and cross-adapter sample parity are not.

Issue #65 still needs the closed uniform type set and texture-slot mapping. Issue #63 still requires per-ticket AFK
approval; this prototype does not run that research or settle batching. Multi-material work remains downstream
of #63/#67. The unresolved UI contract and playtest asset choices do not block this generated-texture smoke.

Proposed usability follow-up, **not implemented**: add an explicit `--interactive` mode which retains the verified image
until Escape/window close, while preserving the current automatic smoke as the default. This is a behavior-changing
feature, not part of the readability refactor. A separate technical next slice is a two-frame single-material check for
stale tint/alpha state.

## Isolation

Directory: `C:/src/git/gh/JohnLudlow/monogame-smoke-isolated/prototypes/monogame-single-material/`. Herdr no-focus
workspace `wH`, tab `wH:t1`, runtime pane `wH:p1`. Branch: `ai/feature/monogame-single-material-smoke`. Parent:
`2778ca2c5cfe3f06a3ec834e8412cc0f3803703f`. Submodule: `17f2fadc7e284ccd38ad18320efb973096cf4d9b` (unchanged, clean). No
commits, pushes, PRs, GitHub writes, shared-checkout edits, or Stride/TUI changes.
