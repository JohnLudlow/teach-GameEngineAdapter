# Source snapshot

This snapshot identifies the throwaway source retained for issue #60. No production source was changed.

- Source revision: `3e35c54e63016a0f344f6b5851689b29133f7535`
- Branch: `prototype/60/tui-elements`
- Snapshot time: revision 2 captured during the approved four-hour session ending `2026-12-07T15:44:41Z`
- Revision note: this file now records the revision-2 source. The initial prototype snapshot is preserved at
  `evidence/source-snapshot-initial.md`; original V1-V6 evidence remains under `evidence/`.
- Hash command:

```bash
find . -type f \( -name '*.cs' -o -name '*.csproj' -o -name 'global.json' \) -not -path '*/bin/*' -not -path '*/obj/*' -print0 | sort -z | xargs -0 sha256sum
```

- Build outputs under `bin/` and `obj/` are disposable. Evidence captures under `evidence/` are retained separately.

| File | SHA-256 |
| --- | --- |
| `HeadlessSelfCheck/HeadlessSelfCheck.csproj` | `920b504b914e1bda196b842d9b262c89c7a9c57eec93214ee65ded44f697055d` |
| `HeadlessSelfCheck/Program.cs` | `984b2bb1b9a40dfc8251be2cc3be87d24248475c3ae0aa6779b45e300746486c` |
| `TerminalRunner/Program.cs` | `d66e06cc4346f0a03cc1d05e7c281dc3d6a294265112280934f038b2cbb20905` |
| `TerminalRunner/TerminalRunner.csproj` | `6694d4b07fa3c2cf02518bfb7d6384b5b81fa125a70b6cfb187daa1324e5e5a0` |
| `UiModel/ModelTypes.cs` | `f7b9faa083b3d66eaacb57689bad895a37a2154ee90fe8bd6d8954f55ab7a486` |
| `UiModel/UiClient.cs` | `bc34519681ae85b6ac92da030f24f53dcfd5fdd98de4e90db220f52e697f0a04` |
| `UiModel/UiModel.csproj` | `2fdbb0ccdef922bfda5b379cbc768b7c0c1cfce3b8a8f7dcdacecb06b4e736d7` |
| `UiModel/UiState.cs` | `59d7f0038bd259e688e52fb142c6e5ff3246b9d23bed320c56ebca6ac89afdf5` |
| `global.json` | `5d9f7839d9ec35739ede461f8ab097a24129d3d454d3d04815ac10bf67d83b88` |

The retained documentation files are `README.md`, `EVIDENCE.md`, `FINDINGS.md` and `TERMINAL-WALKTHROUGH.md` in this
directory. The final evidence tree includes the preflight log, licence graph, package JSON, headless logs and terminal
ANSI/text captures.
