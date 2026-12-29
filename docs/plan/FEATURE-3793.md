# FEATURE-3793 — Release v3.0.1 with a package icon

**Status:** TODO
**Type:** FEATURE
**Branch:** `feature/feature-3793-release-301`
**Run:** feature/2026-12-29-release-301

## Objective

Cut **Enigma.Core 3.0.1**, whose only change is that the package carries its icon, so that nuget.org and the package
managers show it instead of the default one.

## Context & constraints

- nuget.org reads the icon from the package (`<icon>` in the nuspec). It has no setting for it on the website, and a
  published version cannot be changed. 3.0.0 is published, so the icon needs a new version.
- NuGet accepts PNG and JPEG up to 1 MB and recommends 128×128 with a transparent background. `PackageIconUrl` is
  deprecated.
- The icons are in the Branding repository, `Apps/final3/core/`: an `.ico`, two SVGs, and PNGs from 16 to 256 pixels.
- The project file already packs `README.md` and `LICENSE.md` at the package root.
- Since the `3.0.0` tag, `HEAD` adds one migration guide and nothing else. No package is outdated or vulnerable.
- No change to C# code, dependencies or target frameworks. No tag, no push, no publish.

## Steps

1. **Icon:** copy `enigma-core-128.png` from the Branding repository to `packaging/icon/`, byte for byte.
2. **csproj:** `<Version>` → `3.0.1`; add `<PackageIcon>` and the packed `<None>` item; rewrite `<PackageReleaseNotes>`:
   what 3.0.1 is, then the warning for those who come from 2.x, ending with `See RELEASENOTES.md for the full details.`
3. **`RELEASENOTES.md`:** prepend a short `Enigma.Core v3.0.1 Release Notes` section. Leave the older ones untouched.
4. **`docs/RELEASE.md`:** the package contents to check gain the icon; the list of existing tags gains `3.0.0`.
5. **`CLAUDE.md`:** the project layout gains `packaging/icon/`.
6. **Verify:** full build, whole suite, then pack-verify into `./artifacts/verify`, inspect, delete.
7. **Print the runbook.** Never run it.

## Acceptance criteria

- The packed version is `3.0.1`, and the nuspec holds `<icon>enigma-core-128.png</icon>`.
- The PNG at the package root is identical to the one in the Branding repository: 128×128, transparent, under 1 MB.
- Title, license, readme, release notes and per-framework dependencies are correct; `README.md` and `LICENSE.md` are
  embedded; the verify directory held only the `.nupkg` and is deleted.
- Apart from the icon, the version and the release notes, the package matches 3.0.0: same files, same public API, same
  dependencies.
- The 3.0.0 and older sections of `RELEASENOTES.md` are unchanged.
- The build has no warning beyond the baseline and the whole suite passes.
- The tag, pack and push commands are printed, not run.

## Out of scope

- An icon for the other libraries' packages.
- Showing the icon in the README, the SVG sources and the `.ico`: the Branding repository keeps them.
- `docs/migrations/2.0.0-to-3.0.0.md`: it applies to 3.0.1 as it stands.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which PNG? | `enigma-core-128.png` | The size NuGet recommends; clients scale it down | 256: larger than recommended, with no gain at the sizes shown; 64 and below: blurred on the package page |
| Where in the repository? | `packaging/icon/` | The application repositories keep their icons under `packaging/` | `assets/`: a second convention; a path to the Branding repository: breaks the build on any other machine |
| File name in the package? | `enigma-core-128.png`, at the root | Same pattern as the README and the license; says where the file comes from | `icon.png`: a rename with no benefit |
| Patch or minor? | Patch, 3.0.1 | No API, behaviour or dependency change; also what was asked | 3.1.0 |
| README what's-new callout? | Unchanged, "3.0" | It covers 3.0.x, and an icon is no news to a user, while the breaking changes still are | A 3.0.1 callout, which would hide them |
| `<PackageReleaseNotes>`? | One line on 3.0.1, then the 2.x warning | nuget.org shows only the notes of the version viewed, and many will go from 2.x straight to 3.0.1 | The icon alone; the full 3.0.0 text again |
| `SECURITY.md`? | Unchanged | It supports `3.0.x` | — |
| A test for the icon? | No | `dotnet pack` fails when the file is missing (NU5046), and pack-verify inspects the result | A packaging test: new infrastructure |
| One phase or several? | One | House shape for a routine release | A separate phase for the icon |
