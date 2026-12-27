# CODE-REVIEW-0687 — [Low] Cut stream helper allocations — DONE

**Branch:** `review/code-review-0687-stream-allocations`
**Plan:** `docs/plan/CODE-REVIEW-0687.md` · finding PERF-01

## Summary

The typed stream extensions share one little-endian helper, `LittleEndianStream`, and allocate no buffer: the stack
serves the synchronous calls on net10.0, the array pool the asynchronous ones and netstandard2.0. Each extension is
now a one-line call, and a null stream is an `ArgumentNullException` everywhere. The random-source half of the finding
was done by CODE-REVIEW-34D2.

## Files touched

- Created: `src/Enigma.Core/Extensions/LittleEndianStream.cs`,
  `tests/Enigma.Core.UnitTests/Extensions/StreamExtensionsLittleEndianTests.cs`
- Modified: `src/Enigma.Core/Extensions/StreamExtensions.{Bool,Bytes,Double,Float,Int16,Int32,Int64}.cs`,
  `src/Enigma.Core/Extensions/StreamReadHelpers.cs`, `RELEASENOTES.md`

## Decisions taken at build time

- Pooled buffers are cleared on return, as elsewhere in the library: the values may be sensitive.

## Deviations & follow-ups

- The asynchronous reads still allocate their tasks, as any `Task<T>` method does.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2076 passed, 0 failed (4 new tests: exact bytes, one-byte reads, zero allocation, stream guard).
- The whole suite, compiled in a scratch folder against the `netstandard2.0` build of the library, also passes:
  2076 passed, 0 failed. This covers the code paths that the net10.0 build does not contain.
