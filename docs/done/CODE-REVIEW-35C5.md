# CODE-REVIEW-35C5 — [Medium] Guard stream extension inputs — DONE

**Branch:** `review/code-review-35c5-guard-stream-extensions`
**Plan:** `docs/plan/CODE-REVIEW-35C5.md` · finding EXC-03

## Summary

The byte, length-value and tag-length-value stream extensions check the stream, the payload and the count before
touching the stream. A null payload no longer leaves a tag behind, and no `NullReferenceException` or
`OverflowException` reaches the caller.

## Files touched

- Modified: `src/Enigma.Core/Extensions/StreamExtensions.{Bytes,LengthValue,TagLengthValue}.cs`, `RELEASENOTES.md`
- Created: `tests/Enigma.Core.UnitTests/Extensions/StreamExtensionsGuardTests.cs`

## Decisions taken at build time

- `ReadByteAsync` and `WriteByteAsync`, in the same file, get the stream guard too.
- The four empty `<exception cref="IOException">` tags of that file now say when it is thrown.

## Deviations & follow-ups

- The length-value and tag-length-value *reads* have no guard of their own; the stream check reaches them through the
  primitive reads (CODE-REVIEW-0687).
- Documentation sweep: nothing stale in `docs/guides/extensions.md`.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 1985 passed, 0 failed (4 new tests).
