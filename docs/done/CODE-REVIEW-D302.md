# CODE-REVIEW-D302 — [Medium] Make cipher I/O truly async — DONE

**Branch:** `review/code-review-d302-cipher-pump`
**Plan:** `docs/plan/CODE-REVIEW-D302.md` · finding ASYNC-01

## Summary

Block and stream ciphers run through one internal pump, `CipherPump`, that performs awaited I/O only and flushes after
the final block. They now work on streams that refuse synchronous calls. A cancelled or failed encryption no longer
writes a final block on its way out.

## Files touched

- Created: `src/Enigma.Core/Symmetric/CipherPump.cs`,
  `tests/Enigma.Core.UnitTests/BlockCiphers/BlockCipherAsyncIoTests.cs`,
  `tests/Enigma.Core.UnitTests/Infrastructure/AsyncOnlyStream.cs`
- Modified: `src/Enigma.Core/Symmetric/BlockCiphers/BlockCipherService.cs`,
  `src/Enigma.Core/Symmetric/StreamCiphers/StreamCipherService.cs`,
  `tests/Enigma.Core.UnitTests/BlockCiphers/BlockCipherStreamLifetimeTests.cs`,
  `tests/Enigma.Core.UnitTests/StreamCiphers/StreamCipherStreamLifetimeAndSizeTests.cs`, `RELEASENOTES.md`
- Deleted: `src/Enigma.Core/Symmetric/BlockCiphers/NonDisposingStreamWrapper.cs`

## Decisions taken at build time

- The final block uses BouncyCastle's allocating `DoFinal()`, then clears the array. It is the overload `CipherStream`
  relied on, and the only one that accepts an empty padded ciphertext while still rejecting a truncated GCM one.

## Deviations & follow-ups

- Individual decrypt progress reports may have different sizes than before; their sum is the same.
- Documentation sweep: the guides already called these methods fully asynchronous, which is now true.
- This dev has two commits. The first, `a08040a`, holds only the deletion of the stream wrapper, because of a staging
  error in the run's own commit script, and does not build on its own; the second holds everything else. History was
  not rewritten: skip `a08040a` when bisecting.
- One fix cycle: the new tests asked `RandomUtils` for 0 random bytes, which it refuses.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2028 passed, 0 failed (20 new cases, all of which fail against the previous library build).
- Compared with the previous build over 11 496 cases (modes, paddings, tag sizes, lengths, buffer sizes from 1 to
  4096, truncated and tampered input): same output, same progress totals, same exceptions and inner messages.
