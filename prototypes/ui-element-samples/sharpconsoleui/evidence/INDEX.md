# Local evidence index

All paths below are relative to this directory. Nothing was uploaded or published.

## Visual-media inventory

No screenshot or video files were found in this sample or in the surrounding teach worktree's
non-generated files during this review. Inventory searched PNG, JPG/JPEG, WebP, GIF, MP4, WebM,
MOV and MKV, excluding the GameEngineAdapter submodule and bin/obj directories.
This does not inventory external chat attachments, other worktrees or recordings outside this worktree.
The terminal captures below are **text snapshots**, not screenshots or video.

## Original terminal observations

- [Start/layout](terminal-start.txt), [last running snapshot](terminal-left-running.txt).
- [Scroll](terminal-scroll.txt), [native wheel](terminal-wheel.txt).
- [Modal](terminal-modal.txt), [modal close](terminal-modal-close.txt), [non-modal](terminal-nonmodal.txt).
- [Mixed model state](terminal-mixed.txt), [content change](terminal-content.txt).
- [Tab steps](terminal-tab-1.txt), [second step](terminal-tab-2.txt), [third step](terminal-tab-3.txt).
- [Pointer click](terminal-mouse-tab.txt), [list-edge attempt](terminal-list-edge-final.txt).
  The latter targeted the panel; it is not a successful list-edge check.
- [Normal exit](terminal-normal-exit.txt), [shell reuse](terminal-shell-reuse.txt).

Other `terminal-*.txt` files retain earlier attempts. Consult [EVIDENCE.md](../EVIDENCE.md)
for statuses and caveats rather than treating every capture as a pass.

## Builds, model checks and dependencies

- Original [build](build.log), [first failed build](build-first.log), [headless report](headless-selfcheck.log).
- Refactor [runner build](readability/build.log), [headless build](readability/headless-build.log),
  [headless report](readability/headless-selfcheck.log): both builds clean; 18 pass, 0 fail, 9 not run.
- [SDK](sdk.txt), [packages](packages.txt), [licences](licenses.txt), [restore](restore.log),
  [main package metadata](sharpconsoleui.nuspec).
- `source-hashes.txt` identifies the **pre-refactor** source; it is historical, not the current source manifest.
- `api-index.txt` is from installed package XML; `upstream-examples.md` is upstream context, not local UI evidence.

## Human feedback and refactor scope

The user reports excellent responsiveness/stability and fewer observed issues than Terminal.Gui.
Recorded as a user observation only; no automated comparative proof was added.
The readability refactor changes structure/comments only. UiModel remains unchanged.
Native interactions were **not rerun** after refactoring, per the parent's request to freeze the review snapshot.
