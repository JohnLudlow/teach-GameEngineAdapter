# SharpConsoleUI: representative #126 prototype

Throwaway candidate experiment, not final selection. All output is local to this directory. The original demo session
was left in unfocused Herdr tab **SharpConsoleUI demo**, `wB:tF`, pane `wB:pH`. Native interactions were
**not rerun after the readability refactor**; an existing process may use the older binary.

## Run

From this directory, in a real ANSI terminal:

```bash
dotnet --version
dotnet restore TerminalRunner/TerminalRunner.csproj --locked-mode
dotnet build TerminalRunner/TerminalRunner.csproj -c Release --no-restore
dotnet TerminalRunner/bin/Release/net10.0/TerminalRunner.dll
```

Separate headless path (no terminal initialization or SharpConsoleUI reference):

```bash
dotnet run --project HeadlessSelfCheck/HeadlessSelfCheck.csproj -c Release
```

SDK is pinned exactly to installed **10.0.405**. SharpConsoleUI is pinned exactly to **2.11.1**;
`TerminalRunner/packages.lock.json` retains the dependency graph. No substitutions were made. `UiModel` and `UiClient`
are copied unchanged from `../terminal.gui/UiModel`. The existing headless scenarios were split into named groups
without changing their assertions or order. Their Terminal.Gui wording and R2/R3 IDs are inherited model scenarios, not
SharpConsoleUI terminal assertions.

## Architecture and reading order

1. `TerminalRunner/Program.cs`: starts the demo.
2. `TerminalRunner/DemoControls.cs`: constructs retained native controls and composes the screen.
3. `TerminalRunner/DemoApplication.cs`: wires callbacks, synchronizes model state, handles shortcuts, opens overlays and
   queues idle updates on the UI thread. Comments explain the feedback guard and native/model gaps.
4. `UiModel/UiClient.cs`, `UiState.cs`, `ModelTypes.cs`: unchanged engine-neutral behavior and state.
5. `HeadlessSelfCheck/Program.cs`: runs the scenario groups in their original order. `LayoutAndScrollChecks`,
   `PanelChecks`, `StateAndEventChecks` and `FollowUpChecks` contain the existing assertions; `CheckReport` collects and
   prints results. There is no native UI dependency in this project.

The dependency direction is runner → model and self-check → model. There is no production solution wiring. Native
callbacks update UiClient, then a guarded synchronization updates retained controls. Keyboard shortcuts and idle ticks
retain their original timing, event origins and native behavior.

## Try these interactions

- Tab / Shift+Tab: native focus through the form, list, tabs and outer buttons. Arrows: native list/tabs.
- H/J/K/L: horizontal/vertical native panel scroll. Wheel: native panel wheel handling.
- F2: modal window. Tab then Enter activates Close. F3: non-modal window.
- F4: update label/list content on the same controls.
- F5: model checkbox Mixed; F6: programmatic Checked. Mixed is **not a native tri-state glyph**.
- F10: normal exit. Large terminals show a centered fixed 88×40 window.

The header reports native focus separately from model focus. They can differ: this deliberately avoids forcing native
focus during state synchronization, but does not implement a complete bidirectional focus adapter. Native scroll offsets
are displayed, not synchronized into the fixed-viewport model.

## Results

Build: 0 warnings/errors. Unchanged-model headless: **18 pass, 0 fail, 9 not run**. Real-terminal: representative
composition, scrolling, modal close, content changes, model event origins, idle updates and normal exit observed. Full
V1–V6 conformance is **not established**. See [EVIDENCE.md](EVIDENCE.md) for precise status and
[FINDINGS.md](FINDINGS.md) for comparison and gaps. [Local evidence index](evidence/INDEX.md) lists captures, validation
logs and the visual-media inventory.

User feedback: responsiveness/stability were excellent, with fewer observed issues than Terminal.Gui. This is a user
observation, not automated comparative proof.

## Retained captures and user recording

No screenshot image or video was retained for this sample. Its [start capture](evidence/terminal-start.txt),
[modal capture](evidence/terminal-modal.txt) and [scroll capture](evidence/terminal-scroll.txt) are searchable terminal
text, not images. See the [local evidence index](evidence/INDEX.md) for provenance and the media inventory.

Use the normal terminal launch above for a short recording. Useful sequences are idle updates, list/tab navigation,
scrolling, modal open/close, then content changes without losing state. The process stays open until F10. Record the
source/build used: an older live Herdr process is not proof of the refactored source. Add supplied video/GIF issue
attachment URLs to the evidence index; no attachment is claimed until it exists.

## Known limitations

- Native/model focus can diverge; native scrolling does not emit model scroll notifications.
- Native checkbox is boolean-only; Mixed appears in diagnostic text, not a native tri-state glyph.
- Full cross-group Tab traversal, list-edge behavior and the exact Terminal.Gui mouse sequence remain unverified.
- StbImageWriteSharp's package licence declaration is missing.
- Headless checks establish model behavior, not native appearance, input stability or cleanup.
- The readability refactor was built and self-checked, but native interactions were not rerun.

Retain for #116/#117/#118. No production wiring, submodule edits, commit, push, PR or GitHub edits.
