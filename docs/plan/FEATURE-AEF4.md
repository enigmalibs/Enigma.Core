# FEATURE-AEF4 — Release v3.0.0

**Status:** TODO
**Type:** FEATURE
**Branch:** `feature/feature-aef4-release-300`
**Run:** feature/2026-12-27-release-300

## Objective

Cut **Enigma.Core 3.0.0**: the release that ships the 25 findings of the 2026-12-26 review. The version number follows
SemVer from a measured comparison with the published 2.0.0, not from an impression of the changes.

## Why the version is 3.0.0

The packages built from the `2.0.0` tag and from `HEAD` (`fddb59f`) were compared with Microsoft's ApiCompat tool, and
a program compiled against 2.0.0 was run on the new build.

- **Public API:** 225 incompatibilities over the three 2.0.0 target frameworks, so 75 distinct ones: 10 public types
  removed (CP0001), 60 members removed (CP0002: 30 named factory methods, on the interface and on the class) and
  5 members added to existing interfaces (CP0006).
- **Binary:** the 2.0.0-compiled program fails with `MissingMethodException` or `TypeLoadException` on every factory,
  extension-method and `IX509CertificateService` call. ApiCompat does not report the last one.
- **Source:** the same program recompiles unchanged. Implementers and test doubles do not.
- **Behaviour:** calls that used to succeed now throw (`IsRevoked`, `IssueCertificate`, `GenerateRsaKey`, `ParseUri`),
  and `ExportPkcs12` writes archives that old software cannot open.
- **Target frameworks:** `net8.0` is dropped.

Any one of the first, second, fourth and fifth points rules out a minor version.

## Context & constraints

- 2.0.0 is published on nuget.org. Tags are bare (`1.0.0`, `1.1.0`, `2.0.0`), and `main` is the published branch.
- `RELEASENOTES.md` already has an *Unreleased* section, written finding by finding. It has no heading for the version,
  no migration help beyond one line per break, and no *Compatibility* section.
- `<Version>` and `<PackageReleaseNotes>` still describe 2.0.0 (follow-up of CODE-REVIEW-5BA6).
- No `src/` behaviour change, no test change, no tag, no push, no publish.

## Steps

1. **csproj:** `<Version>` → `3.0.0`; `<PackageReleaseNotes>` rewritten, breaking changes first, ending with
   `See RELEASENOTES.md for the full details.`; `<Description>` and `<PackageTags>` checked against the shipped surface.
2. **Dependency refresh:** `PolySharp` 1.16.0 → 1.17.1 in `Directory.Packages.props`. It is the only outdated package.
   It is compile-only, so check that the public surface of the `netstandard2.0` asset does not move.
3. **`RELEASENOTES.md`:** rename *Unreleased* to `Enigma.Core v3.0.0 Release Notes` and restructure it like 2.0.0:
   summary, *Breaking Changes & Migration*, *New Features*, *Fixes*, *Dependencies*, *Compatibility*, *Version*. Keep
   every fact already there. Check each claim against `src/` or a test. Leave the older sections untouched.
4. **`README.md`:** what's-new callout → 3.0; replace the relative links, which are dead on nuget.org, as the
   `dotnet-release` rules require; complete the list of guides, which omits the checksums.
5. **`SECURITY.md`:** supported version → `3.0.x`.
6. **`docs/RELEASE.md`:** `dotnet test` needs `--solution` with the Microsoft.Testing.Platform runner, and the current
   command fails; the list of existing tags gains `2.0.0`.
7. **Snippet gate:** compile every C# snippet of the guides and of the README quick start against the 3.0.0 build, and
   fix any mismatch. Record the coverage table.
8. **Verify:** full build, whole suite, ApiCompat again on the final package, then pack-verify into
   `./artifacts/verify`, inspect, delete.
9. **Print the runbook.** Never run it.

## Acceptance criteria

- The packed version is `3.0.0`; the nuspec's title, license, readme, release notes and per-framework dependencies are
  correct; `README.md` and `LICENSE.md` are embedded; the verify directory held only the `.nupkg` and is deleted.
- The release notes cover every incompatibility ApiCompat reports, and every behavioural break, with what to change.
- The 2.0.0, 1.1.0 and 1.0.0 sections of `RELEASENOTES.md` are unchanged.
- The packed README has no relative link and announces 3.0.
- `SECURITY.md` and `docs/RELEASE.md` match 3.0.0, and the test command in `docs/RELEASE.md` runs.
- Every guide and README snippet is verified, with the coverage recorded in the completion doc.
- The build has no warning and the whole suite passes.
- The tag, pack and push commands are printed, not run.

## Out of scope

- Compatibility shims for the removed members.
- A separate `docs/migrations/2.0.0-to-3.0.0.md`: the migration fits in the release notes.
- Package validation in the build (`EnablePackageValidation`): useful, but new build infrastructure.
- Historical records: `docs/plan/`, `docs/done/`, `docs/review/`, `docs/migrations/`.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Major, minor or patch? | Major, 3.0.0 | Public members are gone, interfaces have new required members, and existing binaries fail to load them | 2.1.0: a consumer updating within 2.x would crash at run time |
| Put the old members back to stay on 2.x? | No | The review removed them on purpose, and `netstandard2.0` has no default interface members to soften it | Restoring them beside `Create` |
| One work item or several phases? | One item, one phase | House shape for a routine release; the diff is documentation and two version numbers | A separate phase for the dependency |
| Order of the notes | Breaking changes first | Same order as 2.0.0, and what an upgrading consumer needs first | The template's order, new features first |
| Take PolySharp 1.17.1? | Yes | Not part of a coupled set, compile-only, never reaches consumers | Holding it back |
| Relative links in the README | Remove them | They render as empty links on nuget.org, where the README is the landing page | Keeping them as 2.0.0 did; absolute GitHub links, which break on a rename |
| Support window in `SECURITY.md` | `3.0.x` only | The page already promises fixes for the latest version only; same choice as 2.0.0 | Keeping a `2.0.x` row |
| How to verify the snippets? | Compile them | Eleven guides changed since 2.0.0, and nothing else catches drift | Reading them against `src/` |
