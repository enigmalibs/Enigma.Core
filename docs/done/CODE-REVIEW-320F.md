# CODE-REVIEW-320F — [Low] Share the BouncyCastle guard walk — DONE

**Branch:** `review/code-review-320f-shared-isolation-guard`
**Plan:** `docs/plan/CODE-REVIEW-320F.md` · finding TEST-03

## Summary

The reflection walk behind the BouncyCastle isolation tests exists once, in
`tests/Enigma.Core.UnitTests/Infrastructure/BouncyCastleIsolation.cs`. The twelve guard tests keep their own sanity
checks and call it.

## Files touched

- Created: `tests/Enigma.Core.UnitTests/Infrastructure/{BouncyCastleIsolation,BouncyCastleIsolationSelfTests}.cs`
- Modified: `tests/Enigma.Core.UnitTests/Api/BouncyCastleIsolationTests.cs` and the eleven
  `*BouncyCastleIsolationTests.cs` under `BlockCiphers/`, `Certificates/`, `Checksum/`, `Encoding/`, `Hashing/`,
  `KeyDerivation/`, `Otp/`, `Padding/`, `Pqc/`, `PublicKey/` and `StreamCiphers/`; `CLAUDE.md`

## Decisions taken at build time

- The shared assertion refuses an empty set of types, so a misspelled namespace cannot pass by checking nothing.
- The block-cipher test no longer asserts that `BlockCipherPaddingFactory` and `BlockCipherEngineFactory` are not
  exported: earlier items of this run removed both types.

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- The twelve copies were compared after normalizing names: the walk was the same in all of them.
- Build 0 warnings; 2084 passed, 0 failed: the 13 tests of the twelve classes remain, and 3 new ones show that the walk
  finds a leak in each position it covers and ignores members callers cannot see.
- In a scratch copy of the library with three planted leaks, the assembly-wide test and the hashing test fail and name
  the leaking members.
