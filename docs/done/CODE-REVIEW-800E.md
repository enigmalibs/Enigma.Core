# CODE-REVIEW-800E — [Low] Fix argument exception details — DONE

**Branch:** `review/code-review-800e-argument-details`
**Plan:** `docs/plan/CODE-REVIEW-800E.md` · finding EXC-06

## Summary

Argument exceptions from padding and key PEMs name the caller's parameter and describe the real problem: `data` for an
invalid length, `padding` for an undefined scheme, `pem` and "public-key" for a malformed public key.

## Files touched

- Modified: `src/Enigma.Core/Internal/PemEnvelope.cs`, `src/Enigma.Core/Padding/{PaddingMapper,PaddingService}.cs`,
  `src/Enigma.Core/Symmetric/BlockCiphers/BlockCipherService.cs`,
  `tests/Enigma.Core.UnitTests/PublicKey/RsaKeyTests.cs`,
  `tests/Enigma.Core.UnitTests/Padding/PaddingServiceFactoryTests.cs`,
  `tests/Enigma.Core.UnitTests/BlockCiphers/BlockCipherValidationTests.cs`, `RELEASENOTES.md`

## Decisions taken at build time

- Two defects found while probing the same function are fixed with it: malformed DER in a public-key PEM reported
  BouncyCastle's parameter names (`obj`, `seq`), and a key of an unknown algorithm leaked `SecurityUtilityException`.
- The unsupported-scheme check is testable after all, through the block cipher, so it has a test.

## Deviations & follow-ups

- **Follow-up:** an *unencrypted* private-key PEM with corrupt content still reports `CryptographicException` ("the
  password may be incorrect"), because BouncyCastle raises the same `PemException` for both cases. Changing it alters
  an exception type the review did not question.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2067 passed, 0 failed (5 new cases).
