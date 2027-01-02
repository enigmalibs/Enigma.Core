# FEATURE-23C5 — Release v3.1.0

**Status:** DONE
**Run:** feature/2027-01-02-hkdf-release-310
**Plan:** `docs/plan/FEATURE-23C5.md`

## Summary

Enigma.Core is ready to be published as **3.1.0**, the minor release that adds HKDF. The version, the package
description and tags, the release notes, the README callout, the security policy and the runbook are updated, and the
package was built and inspected. Compared with the published 3.0.1, the public API gains five types and loses or changes
nothing. Tagging and publishing are left to the maintainer.

## Files/modules touched

- Modified: `src/Enigma.Core/Enigma.Core.csproj` (`<Version>`, `<Description>`, `<PackageTags>`,
  `<PackageReleaseNotes>`), `RELEASENOTES.md`, `README.md` (what's-new callout), `SECURITY.md`, `docs/RELEASE.md`
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-23C5.md`; created `docs/done/FEATURE-23C5.md`

## Deviations & follow-ups

- No deviation from the plan.
- **Dependencies:** `dotnet list package --outdated`, `--vulnerable` (transitive included) and `--deprecated` report
  nothing for either project. Nothing moved.
- **Target frameworks:** `netstandard2.0;net10.0` is the house set. Nothing to normalize.
- Documentation sweep: `docs/RELEASE.md` (list of tags) and `SECURITY.md` were updated, as planned. `CLAUDE.md` and the
  guides state no version. `docs/migrations/` covers 2.0.0 to 3.0.0 and still applies.
- **Follow-up, yours to decide:** the copyright line of `Directory.Build.props`, which goes into the package, says 2026.
- Tagging, packing into `artifacts/` and publishing are the maintainer's: the commands are in the run's report and in
  `docs/RELEASE.md`. `packaging/pack.sh` deletes every untracked file, the older packages in `artifacts/` included.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which 3.0.1 to compare with? | The one published on nuget.org, through `PackageValidationBaselineVersion` | It is what users have; the copy in `artifacts/` is a local build | The local file |
| The strict comparison printed nothing at first: trust it? | No: its marker file in `obj/` was deleted and it was run again | The SDK skips the validation when that marker is newer than the package inputs, so a silent run proves nothing | Reporting "no difference" |
| The sample in the release notes? | A complete one, with its `using` lines, compiled with the guide's | A fragment cannot be checked | A one-line fragment |
| The callout's sentence for 2.x users? | Kept to two facts: one `Create` method, stricter checks | The callout is one paragraph; the 3.0.0 section has the rest | Repeating the 3.0 callout in full |

## Build/test evidence

- **Baseline:** recorded in `docs/done/FEATURE-4955-PHASE01.md` (0 warnings, 2085 tests).
- `dotnet build Enigma.Core.slnx -c Release --no-incremental`, at 3.1.0: 0 warnings, 0 errors on both target frameworks.
- `dotnet test --solution Enigma.Core.slnx -c Release`: 2283 of 2283 passed, 0 skipped. No test added: no C# changed.
- **Pack-verify** (`dotnet pack … -o ./artifacts/verify`): one file, `Enigma.Core.3.1.0.nupkg`, no `.snupkg`. The
  folder was deleted; `artifacts/` holds its two older packages, untouched.
  - nuspec: version `3.1.0`; the title; `<license type="file">LICENSE.md</license>`; `<readme>README.md</readme>`;
    `<icon>enigma-core-128.png</icon>`; the description reads "key derivation (PBKDF2, Argon2, HKDF)"; the tags have
    `hkdf`; the release notes start with 3.1.0 and end with `See RELEASENOTES.md for the full details.`
  - `README.md` in the package is the repository's, 4402 bytes, announces 3.1 and has no relative link. `LICENSE.md`
    and the icon are the repository's files, byte for byte.
  - Dependencies, identical to 3.0.1: BouncyCastle.Cryptography 2.7.0 for both frameworks, and System.Buffers 4.6.1
    for `netstandard2.0` only.
  - Files: the same eight as in 3.0.1 (nuspec, license, readme, icon, and an assembly with its XML documentation per
    framework).
- **Public API against the published 3.0.1**, with the SDK's package validation:
  - default mode, which reports what breaks: the pack succeeds, with nothing reported;
  - strict mode, which reports every difference: CP0001 × 10, the five HKDF types on each of the two frameworks, and
    CP0003 × 2, the assembly version. Nothing else.
- `RELEASENOTES.md`: 51 lines added above the 3.0.1 section, none removed or changed.
- **Snippet verification**, against the 3.1.0 build, in a scratch project that is not committed. Each snippet was
  extracted word for word, compiled without a warning and run to its end. A symbol is a namespace, a type, a member, an
  enum value or a named argument of Enigma.Core, counted once per snippet.

| File | Snippets | Symbols | Mismatches | Uncertain |
|---|---:|---:|---:|---:|
| `docs/guides/key-derivation.md` | 5 | 83 | 0 | 0 |
| `README.md` (quick start) | 1 | 6 | 0 | 0 |
| `RELEASENOTES.md` (the 3.1.0 sample) | 1 | 13 | 0 | 0 |
| **Total** | **7** | **102** | **0** | **0** |

- The other guides were not touched in this release, and no API they use changed.
