# FEATURE-23C5 — Release v3.1.0

**Status:** TODO
**Type:** FEATURE
**Run:** feature/2027-01-02-hkdf-release-310

## Objective

Prepare **Enigma.Core 3.1.0**, the minor release that adds HKDF (`FEATURE-4955`): version, package metadata, release
notes, a verified package, and the commands that publish it, printed for the maintainer.

## Context & constraints

- **Precondition:** `FEATURE-4955` is `DONE`. A 3.1.0 without HKDF has nothing to release: if that item is quarantined,
  this one is not built and stays `TODO`.
- 3.0.1 is published and tagged `3.0.1`; the tags are bare (`1.0.0` … `3.0.1`). The default branch is `main`.
- A routine release in the sense of the `dotnet-release` skill: one phase.
- 3.1.0 only adds public API. An application built against 3.0.x runs on it unchanged.
- The target frameworks are the house set already, `netstandard2.0;net10.0`: nothing to normalize.
- `packaging/pack.sh` runs `git clean -dxf`. It is never run here: the check packs with `dotnet pack` into a scratch
  folder under `artifacts/`, which git ignores.
- The run never tags, pushes or publishes.

## Steps

1. **`Enigma.Core.csproj`:** `<Version>` → `3.1.0`; `<Description>` and `<PackageTags>` name HKDF; `<PackageReleaseNotes>`
   says what 3.1.0 adds, that nothing breaks from 3.0.x, keeps the warning for those who come from 2.x, and ends with
   `See RELEASENOTES.md for the full details.`
2. **`RELEASENOTES.md`:** prepend `Enigma.Core v3.1.0 Release Notes` (*New Features*, *Dependencies*, *Compatibility*,
   *Version*). The older sections stay untouched.
3. **`README.md`:** the what's-new callout becomes 3.1, and still tells a 2.x user to recompile.
4. **`SECURITY.md`:** the supported line becomes `3.1.x`.
5. **`docs/RELEASE.md`:** the list of existing tags gains `3.0.1`.
6. **Dependencies:** `dotnet list package --outdated` and `--vulnerable`. Test-only packages move if the suite stays
   green. BouncyCastle moves only in a work item of its own, as in `FEATURE-797D`; a newer version is a follow-up.
7. **Verify:** full build, whole suite, then pack into `artifacts/verify`, compare with the 3.0.1 package, inspect, and
   delete the folder.
8. **Print the runbook.** Never run it.

## Acceptance criteria

- The packed version is `3.1.0`. The nuspec has the right title, license file, readme, icon and release notes, and the
  description and tags name HKDF.
- `README.md`, `LICENSE.md` and the icon are in the package; `README.md` is not empty and has no relative link.
- The dependencies per target framework are those of 3.0.1, unless step 6 moved one and the notes record it.
- Compared with the 3.0.1 package, the public API only grows: no type or member is removed or changed.
- The verify folder held the `.nupkg` alone, and is deleted.
- The 3.0.1 and older sections of `RELEASENOTES.md` are unchanged.
- The build has no warning and the whole suite passes.
- The tag, pack and push commands are printed, not run.

## Out of scope

- Tagging, pushing, packing into `artifacts/` and publishing to nuget.org: the maintainer's, from the runbook.
- A BouncyCastle upgrade.
- A migration guide: nothing to migrate from 3.0.x.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which version? | 3.1.0 | Asked for, and right by SemVer: new API, nothing broken | 3.0.2: a patch does not add API |
| What does "create a release" cover? | The in-repo edits, a verified package and the printed runbook | A published version cannot be changed; the `dotnet-release` skill and the run's rules leave the tag, the push and the publication to the maintainer | Tagging or pushing from the run |
| The README callout? | "What's new in 3.1", with one sentence for 2.x users | The callout follows the minor version; those who skip 3.0 still need the warning | Keeping the 3.0 callout, which hides the new feature |
| `<PackageReleaseNotes>`? | 3.1.0 first, then the 2.x warning, shortened | nuget.org shows only the notes of the version viewed | The feature alone |
| `SECURITY.md`? | `3.1.x` | Its policy is the latest released version | Leaving `3.0.x`, which 3.1.0 makes wrong |
| Description and tags of the package? | In this item | `FEATURE-19C7` did the same for the checksum module: package metadata belongs to the release | In `FEATURE-4955` |
| A newer BouncyCastle, if there is one? | Held back, as a follow-up | It raises the dependency floor of every user; 1.1.0 gave it an item and its own proof | Moving it inside a feature release |
| How to show that nothing breaks? | The SDK's package validation against the 3.0.1 package, for one pack, from the command line | It compares the real packages and adds nothing to the project | The source diff alone |
| One phase or several? | One | House shape for a routine release | A phase per document |
