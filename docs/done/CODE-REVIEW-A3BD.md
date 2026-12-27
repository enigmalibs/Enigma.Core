# CODE-REVIEW-A3BD — [Medium] Move tests to xunit.v3 4.x — DONE

**Branch:** `review/code-review-a3bd-xunit-4`
**Plan:** `docs/plan/CODE-REVIEW-A3BD.md` · finding TEST-02

## Summary

The test project moved from `xunit.v3` 3.2.2 to 4.0.4, and from `coverlet.collector`, which Microsoft.Testing.Platform
does not host, to `Microsoft.Testing.Extensions.CodeCoverage` 18.12.0. No test source changed: the 4.x analyzers
report nothing. A coverage run now writes a real report.

## Files touched

- Modified: `Directory.Packages.props`, `tests/Enigma.Core.UnitTests/Enigma.Core.UnitTests.csproj`, `CLAUDE.md`

## Decisions taken at build time

- None beyond the plan.

## Deviations & follow-ups

- The stale "skeleton stage" comment in `Directory.Packages.props` is left to CODE-REVIEW-7BE3, which owns it.
- Documentation sweep: `CLAUDE.md` *Build & test* updated, with the coverage command.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 1957 passed, 0 failed, the same count as before the upgrade; `dotnet test` exit code 0.
- `dotnet test --solution Enigma.Core.slnx -c Release -- --coverage --coverage-output-format cobertura
  --coverage-output coverage.cobertura.xml` wrote a report covering `Enigma.Core`: 1577 of 1648 lines (95.7 %),
  631 of 727 branches (86.8 %).
