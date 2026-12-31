# FEATURE-3135 — NuGet packaging scripts

**Status:** DONE
**Branch:** `feature/feature-3135-pack-scripts`
**Plan:** `docs/plan/FEATURE-3135.md`

## Summary

`packaging/pack.sh`, `pack.ps1` and `pack.bat` clean the repository and write the package to `artifacts/`. They are the
scripts of Enigma.DataEncryption with the library name changed, and nothing else.

## Files/modules touched

- Created: `packaging/pack.sh`, `packaging/pack.ps1`, `packaging/pack.bat`, `docs/plan/FEATURE-3135.md`,
  `docs/done/FEATURE-3135.md`
- Modified: `docs/RELEASE.md` §4, `CLAUDE.md` (*Project layout*, *Build & test*), `docs/roadmap.md`

## Deviations & follow-ups

- No deviation from the plan.
- **`pack.bat` was not run**, and `pack.ps1` ran on PowerShell 7.6 for Linux, not on Windows PowerShell 5.1. Run
  `packaging\pack.bat` once on Windows before relying on it.
- The scripts delete the older packages kept in `artifacts/`. `docs/RELEASE.md` says so.
- When `dotnet pack` fails, the cleaning has already happened: the old packages are gone and there is no new one.
- Documentation sweep: `docs/RELEASE.md` and `CLAUDE.md` were updated, as planned. `README.md`, `RELEASENOTES.md`,
  `SECURITY.md` and the guides are not stale.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| How to run `pack.ps1` without `dotnet` on the `PATH`? | Start PowerShell normally, then change the `PATH` it gives the script | PowerShell installed as a .NET tool needs `dotnet` to start, so it aborted before reaching the script | Counting the abort as a refusal |

## Build/test evidence

- **Baseline** (run branch, `ddafe0b`): 0 warnings, 2085 of 2085 tests pass.
- `dotnet build Enigma.Core.slnx -c Release --no-incremental`: 0 warnings, 0 errors.
- Whole suite, run as two halves side by side with the test runner's namespace filters: 215 (`Certificates`,
  `PublicKey`) + 1870 (everything else) = 2085 passed, 0 failed, 0 skipped. No test added: no C# code changed.
- In scratch clones holding an old package, a leftover `bin/` file and an untracked file:

| Case | `pack.sh` | `pack.ps1` |
|---|---|---|
| Success, from `/` (sh) and from inside `artifacts/` (ps1) | exit 0, only `Enigma.Core.3.0.1.nupkg`, leftovers gone | the same |
| No `<Version>` | exit 1, nothing deleted | exit 1, nothing deleted |
| Copy inside another repository | exit 1, nothing deleted | exit 1, nothing deleted |
| Folder in no repository | exit 1, nothing deleted | not run: the same check as the row above |
| `dotnet` not on the `PATH` | exit 1, nothing deleted | exit 1, nothing deleted |
| `git` not on the `PATH` | exit 1, nothing deleted | exit 1, nothing deleted |
| Compile error | exit 1, no package | exit 1, no package |

- Both packages hold the assemblies and XML documentation of the two target frameworks, `README.md`, `LICENSE.md` and
  `enigma-core-128.png`. They depend on BouncyCastle.Cryptography 2.7.0, and on System.Buffers 4.6.1 for
  `netstandard2.0` only.
- `pack.ps1` is ASCII and parses without error; `pack.bat` is checked out as CRLF; `pack.sh` is executable in git.
