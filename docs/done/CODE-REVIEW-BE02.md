# CODE-REVIEW-BE02 — [Medium] Warn on unverified GCM output — DONE

**Branch:** `review/code-review-be02-gcm-unverified-output`
**Plan:** `docs/plan/CODE-REVIEW-BE02.md` · finding SEC-03

## Summary

`IBlockCipherService.DecryptAsync` and the block-cipher guide now say that output written before a GCM failure is
unauthenticated and must be discarded, and the guide shows the safe way to decrypt to a file. A test pins the
behaviour, so the warning cannot silently become untrue.

## Files touched

- Modified: `src/Enigma.Core/Symmetric/BlockCiphers/IBlockCipherService.cs`,
  `tests/Enigma.Core.UnitTests/BlockCiphers/AesGcmTests.cs`, `docs/guides/block-ciphers.md`

## Decisions taken at build time

- The remarks also say that ECB, CBC and CTR authenticate nothing: a reader of the GCM warning could otherwise
  conclude that the other modes are safer.
- No release note: the behaviour is unchanged.

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2029 passed, 0 failed (1 new test).
