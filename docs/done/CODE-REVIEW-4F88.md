# CODE-REVIEW-4F88 — [Medium] Test the untested failure modes — DONE

**Branch:** `review/code-review-4f88-failure-mode-tests`
**Plan:** `docs/plan/CODE-REVIEW-4F88.md` · finding TEST-01

## Summary

Every failure mode the review listed as untested now has a test for its exact exception type. New here: a stream that
ends early, for every read extension, and cancellation in the middle of a stream, for every streaming service. Corrupt
padding, invalid Hex and Base64 text and out-of-range URI values were covered by CODE-REVIEW-4785 and CODE-REVIEW-3701.

## Files touched

- Created: `tests/Enigma.Core.UnitTests/StreamingCancellationTests.cs`,
  `tests/Enigma.Core.UnitTests/Extensions/StreamExtensionsShortReadTests.cs`,
  `tests/Enigma.Core.UnitTests/Infrastructure/TokenIgnoringStream.cs`

## Decisions taken at build time

- The mid-stream tests use streams that ignore the token. `MemoryStream` observes it itself, which would have hidden a
  missing check in the library.

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2062 passed, 0 failed (25 new cases).
- Mutation check: with the four per-buffer cancellation checks removed from a copy of the library, all 8 mid-stream
  cases fail, while the 19 other cancellation cases still pass.
