# Source snapshot

This snapshot identifies the throwaway source retained for issue #60. No production source was changed.

- Base revision: `3e35c54e63016a0f344f6b5851689b29133f7535` (the checkout the experiment started from; it contains none
  of the prototype).
- Source revision: the prototype source was first committed in `f8ba960` and its folder was renamed in `4d82538`. The
  hashes below were taken from branch `prototype/60/tui-elements` at `b4650f7`, which only removed committed `bin/` and
  `obj/` output.
- Branch: `prototype/60/tui-elements`, pushed to `origin`; pull request #3 targets `main`.
- Snapshot time: hashes refreshed on 2026-12-08 against the committed source, after revisions 3 and 4.
- Revision note: this file now records the revision-4 source, which is the committed source at `b4650f7`. Earlier
  snapshots are preserved: `evidence/source-snapshot-initial.md` (original run) and
  `evidence/source-snapshot-revision-2.md` (revision 2). Only `HeadlessSelfCheck/Program.cs` and
  `TerminalRunner/Program.cs` changed since revision 2.
- Terminal evidence under `evidence/revision-3/` was captured against the revision-3 source. Revision 4 has no committed
  terminal captures; see [EVIDENCE.md](EVIDENCE.md#currency-of-the-evidence).
- Hash command:

```bash
find . -type f \( -name '*.cs' -o -name '*.csproj' -o -name 'global.json' \) -not -path '*/bin/*' -not -path '*/obj/*' -print0 | sort -z | xargs -0 sha256sum
```

- Build outputs under `bin/` and `obj/` are disposable. Evidence captures under `evidence/` are retained separately.

| File | SHA-256 |
| --- | --- |
| `HeadlessSelfCheck/HeadlessSelfCheck.csproj` | `920b504b914e1bda196b842d9b262c89c7a9c57eec93214ee65ded44f697055d` |
| `HeadlessSelfCheck/Program.cs` | `196a19575139a37a8a47cff2424b28417fb6532f2e482cc829480385b16502e0` |
| `TerminalRunner/Program.cs` | `61e8802a9c56eecc62f17e61574d44765c4249f1017f76e5c99a4e346ea718c2` |
| `TerminalRunner/TerminalRunner.csproj` | `6694d4b07fa3c2cf02518bfb7d6384b5b81fa125a70b6cfb187daa1324e5e5a0` |
| `UiModel/ModelTypes.cs` | `f7b9faa083b3d66eaacb57689bad895a37a2154ee90fe8bd6d8954f55ab7a486` |
| `UiModel/UiClient.cs` | `bc34519681ae85b6ac92da030f24f53dcfd5fdd98de4e90db220f52e697f0a04` |
| `UiModel/UiModel.csproj` | `2fdbb0ccdef922bfda5b379cbc768b7c0c1cfce3b8a8f7dcdacecb06b4e736d7` |
| `UiModel/UiState.cs` | `59d7f0038bd259e688e52fb142c6e5ff3246b9d23bed320c56ebca6ac89afdf5` |
| `global.json` | `5d9f7839d9ec35739ede461f8ab097a24129d3d454d3d04815ac10bf67d83b88` |

The retained documentation files are `README.md`, `EVIDENCE.md`, `FINDINGS.md` and `TERMINAL-WALKTHROUGH.md` in this
directory. The final evidence tree includes the preflight log, licence graph, package JSON, headless logs and terminal
ANSI/text captures.
