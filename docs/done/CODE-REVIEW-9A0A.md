# CODE-REVIEW-9A0A — [Low] Copy data in NoPaddingService — DONE

**Branch:** `review/code-review-9a0a-nopadding-copy`
**Plan:** `docs/plan/CODE-REVIEW-9A0A.md` · finding SOLID-03

## Summary

`NoPaddingService` returns a new array from `Pad` and `Unpad`, as `IPaddingService` promises. Clearing a result no
longer clears the caller's input.

## Files touched

- Modified: `src/Enigma.Core/Padding/NoPaddingService.cs`,
  `tests/Enigma.Core.UnitTests/Padding/PaddingServiceFactoryTests.cs`, `RELEASENOTES.md`

## Decisions taken at build time

- None beyond the plan.

## Deviations & follow-ups

- Documentation sweep: the padding guide says the data is returned unchanged, which is about its content and stays true.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2068 passed, 0 failed (1 new test; the one that pinned the aliasing now compares content).
