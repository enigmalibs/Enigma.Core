# CODE-REVIEW-5564 — [Medium] Floor RSA size, flag weak algos — DONE

**Branch:** `review/code-review-5564-weak-choices`
**Plan:** `docs/plan/CODE-REVIEW-5564.md` · finding SEC-04

## Summary

`GenerateRsaKey` refuses keys below 2048 bits. DES, 3DES, Blowfish, CAST5, IDEA, SHA-1 in OAEP and SHA-1 signatures
are now documented as legacy choices, in the XML docs and the guides, like MD5, SHA-1 and ECB already were.

## Files touched

- Modified: `src/Enigma.Core/Asymmetric/PublicKey/{PublicKeyService,IPublicKeyService,RsaOaepHash}.cs`,
  `src/Enigma.Core/RsaSignatureAlgorithm.cs`,
  `src/Enigma.Core/Symmetric/BlockCiphers/IBlockCipherServiceFactory.cs`,
  `tests/Enigma.Core.UnitTests/PublicKey/RsaKeyGenerationTests.cs`, `docs/guides/{block-ciphers,public-key}.md`,
  `RELEASENOTES.md`

## Decisions taken at build time

- `RsaSignatureAlgorithm.Sha1WithRsa` gets a warning too. The review did not list it, but it is the same omission and
  the more serious use of SHA-1: signatures depend on collision resistance, OAEP does not.
- The smaller-key import test creates its 1024-bit key with .NET's own RSA, so it also checks interoperability.

## Deviations & follow-ups

- Certificates can still be issued for a smaller key found in a CSR; the floor covers key generation only, as planned.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2036 passed, 0 failed (5 new cases).
