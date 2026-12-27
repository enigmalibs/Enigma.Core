# CODE-REVIEW-34D2 — [Low] Inject the clock, share the RNG — DONE

**Branch:** `review/code-review-34d2-clock-and-rng`
**Plan:** `docs/plan/CODE-REVIEW-34D2.md` · finding SOLID-05

## Summary

`TotpServiceFactory` has a second constructor that takes the clock, and the tests that raced the system clock use it.
Every random byte in the library now comes from one internal `SecureRandomProvider`, instead of nine `SecureRandom`
instances and a per-thread one.

## Files touched

- Created: `src/Enigma.Core/Internal/SecureRandomProvider.cs`
- Modified: `src/Enigma.Core/Otp/{TotpService,TotpServiceFactory}.cs`, `src/Enigma.Core/Utils/RandomUtils.cs`,
  `src/Enigma.Core/Padding/PaddingMapper.cs`, `src/Enigma.Core/Internal/PemEnvelope.cs`,
  `src/Enigma.Core/Asymmetric/Pqc/{MLDsaService,MLKemService,MLDsaPemService,MLKemPemService}.cs`,
  `src/Enigma.Core/Asymmetric/PublicKey/PublicKeyService.cs`,
  `src/Enigma.Core/Certificates/{X509CertificateService,X509CertUtils}.cs`,
  `tests/Enigma.Core.UnitTests/Otp/TotpTests.cs`, `tests/Enigma.Core.UnitTests/Utils/RandomUtilsTests.cs`,
  `tests/Enigma.Core.UnitTests/BlockCiphers/BlockCipherAsyncIoTests.cs`, `docs/guides/otp.md`, `RELEASENOTES.md`

## Decisions taken at build time

- One instance for all threads rather than one per thread: BouncyCastle's generator locks around every request
  (checked in the 2.7.0 assembly), and an async operation changes threads anyway.

## Deviations & follow-ups

- One TOTP test still reads the system clock, to show that the default constructor does. It brackets the call with two
  readings, so a step boundary cannot fail it.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2072 passed, 0 failed (4 new tests, among them two that use the shared source in parallel).
