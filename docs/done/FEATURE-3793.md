# FEATURE-3793 — Release v3.0.1 with a package icon

**Status:** DONE
**Branch:** `feature/feature-3793-release-301`
**Plan:** `docs/plan/FEATURE-3793.md`

## Summary

Enigma.Core is ready to be published as **3.0.1**. The package now carries its icon, the 128×128 PNG of the Branding
repository, which nuget.org and the package managers read from the package. Nothing else changes for a user of 3.0.0:
no C# file, dependency or target framework moved.

## Files/modules touched

- Created: `packaging/icon/enigma-core-128.png`, `docs/plan/FEATURE-3793.md`, `docs/done/FEATURE-3793.md`
- Modified: `src/Enigma.Core/Enigma.Core.csproj` (`<Version>`, `<PackageIcon>`, `<PackageReleaseNotes>`, packed item),
  `RELEASENOTES.md`, `docs/RELEASE.md`, `CLAUDE.md`, `docs/roadmap.md`

## Deviations & follow-ups

- No deviation from the plan.
- Documentation sweep: `docs/RELEASE.md` (package contents, list of tags) and the project layout in `CLAUDE.md` were
  updated, as planned. `README.md`, `SECURITY.md` and the guides are not stale.
- The icon is a copy. If the Branding repository changes it, copy it again and release a new version.
- **Follow-up:** the other libraries' packages have no icon either; the same three csproj changes apply.
- Tagging and publishing are left to the maintainer.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| How to show that the package matches 3.0.0? | The SDK's package validation in strict mode, switched on for one pack from the command line | Compares the real packages and adds nothing to the project | Relying on the source diff alone |

## Build/test evidence

- **Baseline** (run branch, `77ba565`): 0 warnings, 2085 of 2085 tests pass.
- `dotnet build Enigma.Core.slnx -c Release --no-incremental`: 0 warnings, 0 errors.
- Whole suite, run as two halves side by side with the test runner's namespace filters: 215 (`Certificates`,
  `PublicKey`) + 1870 (everything else) = 2085 passed, 0 failed, 0 skipped. No test added: no behaviour changed.
- **Pack-verify:** one file, `Enigma.Core.3.0.1.nupkg`, no `.snupkg`. The nuspec holds
  `<icon>enigma-core-128.png</icon>`, and the PNG at the package root is identical to the Branding file: 128×128, RGBA,
  4326 bytes, transparent corners. The verify directory was deleted.
- **Against the 3.0.0 package:** the icon is the only added file. In the nuspec only the version, the icon, the release
  notes and the commit differ. `README.md` and `LICENSE.md` are identical.
- **Public API**, strict comparison with 3.0.0: one difference per target framework, CP0003, the assembly version.
- The XML documentation is identical on `net10.0`. On `netstandard2.0` it has the same lines in another order, among
  the entries of the types PolySharp generates.
- `dotnet list package`: nothing outdated or vulnerable.
