---
technique: "Disposable engine-neutral UI model with separate real-terminal and headless evidence paths"
stack: "C# / .NET 10, Terminal.Gui 2.6.0, Herdr"
status: "discard"
---

# Terminal.Gui 2.6.0 candidate-selection prototype

A time-boxed, throwaway prototype for GitHub issue JohnLudlow/GameEngineAdapter#60. It evaluates provisional
Terminal.Gui 2.6.0 against the accepted V1-V6 UI interactions. It does not select a final UI library.

## Retention and reading guide

The source is retained as a teaching/reference experiment, not promoted to production. “Discard” in the original
experiment metadata means the implementation is disposable; it does not mean delete the source or its evidence.
Historical run/branch notes below are provenance, not instructions to recreate those sessions.

Read the sample in this order:

1. `UiModel/ModelTypes.cs`: engine-neutral values and event vocabulary.
2. `UiModel/UiState.cs` and `UiModel/UiClient.cs`: state and client transitions.
3. `HeadlessSelfCheck/Program.cs`: executable scenarios without a terminal.
4. `TerminalRunner/Program.cs`: native controls, input/event mapping and model sync.
5. `FINDINGS.md` and `USER-REVIEW-ISSUES.md`: why the adapter glue exists and its limits.

The native runner is the historical comparison baseline. Its large composition file has not been structurally rewritten
in this review; do not mistake its organization for a recommended production adapter design. SharpConsoleUI uses the
same model so client behaviour can be compared without changing this baseline.

## Objective

Can provisional Terminal.Gui 2.6.0 support the accepted V1-V6 UI interactions through a disposable engine-neutral
control/state/event model, with separate real-terminal observations and deterministic headless checks of the same client
logic, and what integration costs and limitations are revealed?

## Technique demonstrated

The prototype puts all control, state, event and transition logic in `UiModel`, which has no Terminal.Gui dependency.
`TerminalRunner` maps that model to real Terminal.Gui views and records visible terminal behaviour. `HeadlessSelfCheck`
drives the same model with fixed inputs and writes inputs, expected outcomes, actual assertions and results separately.

Terminal.Gui types stay inside `TerminalRunner`. The headless project references only `UiModel` and never initialises a
terminal. This separation makes model evidence deterministic without claiming it proves terminal appearance, native
focus or shell cleanup.

## Tech stack

- C# projects targeting `net10.0`, pinned by `global.json` to installed SDK `10.0.404` with `latestPatch` roll-forward.
- Terminal.Gui `2.6.0` from nuget.org in `TerminalRunner` only.
- Herdr workspace `w1H`, tab `w1H:t1`, agent pane `w1H:p1`, terminal pane `w1H:p4`. An earlier narrow pane `w1H:p3` was
  closed after the first failed run.
- Base revision `3e35c54e63016a0f344f6b5851689b29133f7535`; the prototype source is committed on branch
  `prototype/60/tui-elements` (see [SOURCE-SNAPSHOT.md](SOURCE-SNAPSHOT.md) for the tested commit and file hashes).

## How to run

Run all commands from `prototypes/ui-element-samples/terminal.gui`. The terminal runner needs an interactive terminal;
use a Herdr pane or another real terminal.

```bash
dotnet --version
dotnet build UiModel/UiModel.csproj -c Release
dotnet build HeadlessSelfCheck/HeadlessSelfCheck.csproj -c Release
dotnet run --project HeadlessSelfCheck/HeadlessSelfCheck.csproj -c Release --no-build
dotnet build TerminalRunner/TerminalRunner.csproj -c Release
dotnet TerminalRunner/bin/Release/net10.0/TerminalRunner.dll
```

In the terminal app, use `Tab` for focus, `Enter` to activate, `B` to switch tabs, `H/J/K/L` to scroll, `S` to select,
`T` to toggle the checkbox, `P` for the programmatic mixed-to-checked transition, `C` to change content, `M` for the
modal, `N` for the non-modal panel, `Esc` to close a panel and `F10` to exit normally.

The exact Herdr commands, inputs and captured evidence are in [TERMINAL-WALKTHROUGH.md](TERMINAL-WALKTHROUGH.md).

## Self-check

`HeadlessSelfCheck/Program.cs` is the self-check. It runs deterministic cases for V1-V6 and writes each input, expected
outcome, actual assertion and result to `evidence/headless-selfcheck.log`.

**Result**: pass — final run 2026-12-07T11:53:25Z, 11 pass, 0 fail, 1 not run. Shell usability after exit is
deliberately not run headlessly; it is a real-terminal check. An earlier run failed one self-check expectation and is
retained at `evidence/headless-selfcheck-first-run.log`.

Revision 2 adds wheel, tab-focus, padding and P-visibility fixes. Its headless result is pass, 15 pass, 0 fail, 3 not
run; real-terminal details are in [evidence/revision-2/RESULTS.md](evidence/revision-2/RESULTS.md).

Revision 3 adds a two-step P transition, modal close fixes and modal tab blocking. The headless result at the committed
source (re-run 2026-12-08) is pass, 18 pass, 0 fail, 9 not run; terminal captures are under `evidence/revision-3/`.
Revision 4 (keyboard focus and button activation) has no committed terminal captures. See
[Currency of the evidence](EVIDENCE.md#currency-of-the-evidence): the real-terminal checks have not been re-run against
the committed source.

## Keep / discard status

- **Status**: discard — answers the bounded candidate question and is disposable.
- **Reasoning**: the prototype demonstrates the technique and records evidence, but it is not production code and does
  not accept a final UI library. Issue #118 owns comparison and final acceptance.
- **Retained**: reproducible scenarios, source snapshot, README, evidence log, terminal captures and findings under
  `prototypes/ui-element-samples/terminal.gui/`.
- **Discarded**: no production interfaces, adapters, game screens or solution wiring were added; the experimental code
  stays local on `prototype/60/tui-elements`.
- **Not performed**: no merge, branch deletion, worktree deletion or issue state change. Handoff comments were posted
  on #116, #117, #118, #49 and #60 on 2026-12-08. The branch was pushed and pull request #3 opened by the user.

## Branch

`prototype/60/tui-elements` — pushed to `origin`; pull request #3 targets `main`. The experiment is not merged and the
branch and worktree have not been deleted.

## Retained captures and user recording

No screenshot image or video is retained in this checkout for Terminal.Gui. The
[start capture](evidence/terminal/01-start.ansi) and [modal capture](evidence/terminal/12-modal-open.ansi) are ANSI
terminal records, not images. See [evidence currency](EVIDENCE.md#currency-of-the-evidence) before attributing a capture
to a source revision.

The normal terminal command above stays open until F10. User recordings can show idle progress, scrolling, tabs and
modal focus recovery. Record the tested source/build and add actual video/GIF issue-attachment URLs to the evidence
record once supplied. No recording or graphical screenshot is claimed by this README.

## Evidence and findings

- [EVIDENCE.md](EVIDENCE.md) — AC001-AC014 map, V1-V6 results, revisions 3 and 4, and the currency of the evidence.
- [FINDINGS.md](FINDINGS.md) — integration costs, limitations and open questions.
- [USER-REVIEW-ISSUES.md](USER-REVIEW-ISSUES.md) — causes and classifications for the five review findings.
- [MOUSE-REPLAY.md](MOUSE-REPLAY.md) — direct wheel and Beta-tab click replay with the debug log.
- [Revision 2 results](evidence/revision-2/RESULTS.md) — revised build, headless and terminal checks.
- `evidence/revision-3/` — revision-3 build, headless log and terminal captures (no results summary file).
- [SOURCE-SNAPSHOT.md](SOURCE-SNAPSHOT.md) — retained source file hashes and revision.
- [TERMINAL-WALKTHROUGH.md](TERMINAL-WALKTHROUGH.md) — reproducible real-terminal steps and pane IDs.
