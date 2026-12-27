# CODE-REVIEW-5BA6 — [Medium] Drop the end-of-life net8.0 — DONE

**Branch:** `review/code-review-5ba6-drop-net80`
**Plan:** `docs/plan/CODE-REVIEW-5BA6.md` · finding STYLE-01

## Summary

The library targets `netstandard2.0;net10.0` and the tests `net10.0`. .NET 8 left support on 2026-11-10; its
consumers resolve the `netstandard2.0` asset, whose public surface is identical (the library has no `#if`).
`dotnet test` now exits 0 on a machine with supported runtimes only.

## Files touched

- Modified: `src/Enigma.Core/Enigma.Core.csproj`, `tests/Enigma.Core.UnitTests/Enigma.Core.UnitTests.csproj`,
  `CLAUDE.md`, `README.md`, `docs/RELEASE.md`, `RELEASENOTES.md`

## Decisions taken at build time

- The test project uses `<TargetFramework>` (singular): the supported set holds one modern target.
- `docs/RELEASE.md` states the rule ("`netstandard2.0` plus every .NET LTS still in support") instead of a list that
  goes stale.

## Deviations & follow-ups

- `<PackageReleaseNotes>` and `<Version>` still describe 2.0.0. The release item must update both before packing.
- The `netstandard2.0` build is proven by compiling, not by running the suite.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`. This item clears its one pre-existing failure (net8.0 leg).
- Build 0 warnings; 1957 passed, 0 failed; `dotnet test` exit code 0.
