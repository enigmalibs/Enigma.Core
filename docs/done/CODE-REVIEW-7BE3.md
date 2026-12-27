# CODE-REVIEW-7BE3 — [Low] Clean up stale leftovers — DONE

**Branch:** `review/code-review-7be3-stale-leftovers`
**Plan:** `docs/plan/CODE-REVIEW-7BE3.md` · finding STYLE-04

## Summary

The unused `CrcParameters.Name` is gone, and no comment describes an earlier stage of the project any more.

## Files touched

- Modified: `src/Enigma.Core/Checksum/CrcParameters.cs`, `src/Enigma.Core/Enigma.Core.csproj`,
  `Directory.Packages.props`, `CLAUDE.md`,
  `tests/Enigma.Core.UnitTests/Infrastructure/{CsvData,SyncProgress}.cs`,
  `tests/Enigma.Core.UnitTests/Extensions/{EncodingExtensionsTests,EncodingExtensionsRoundTripTests}.cs`,
  `tests/Enigma.Core.UnitTests/Certificates/SelfSignedCertificateTests.cs`

## Decisions taken at build time

- Four more comments of the same kind, which the finding does not list, were corrected too: in `SyncProgress`, the two
  `EncodingExtensions*Tests` and `SelfSignedCertificateTests`.
- `CLAUDE.md` and the project file said that `System.Buffers` brings `Span` to netstandard2.0. It brings only
  `ArrayPool`, as a build error during CODE-REVIEW-0687 showed.

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2085 passed, 0 failed, and the same against the `netstandard2.0` build. No new test: only comments
  and an unused member changed.
- `dotnet pack` into a scratch folder: the package holds `net10.0` and `netstandard2.0`, the README and the license.
