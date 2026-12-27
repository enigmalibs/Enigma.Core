# CODE-REVIEW-668F — [Low] Remove unexplained null-forgiving — DONE

**Branch:** `review/code-review-668f-null-forgiving`
**Plan:** `docs/plan/CODE-REVIEW-668F.md` · finding STYLE-03

## Summary

The six null-forgiving operators in the library are gone. The compiler now sees the guard each one relied on.

## Files touched

- Modified: `src/Enigma.Core/Symmetric/BlockCiphers/BlockCipherService.cs`,
  `src/Enigma.Core/Otp/OtpProvisioningService.cs`, `src/Enigma.Core/Certificates/X509CertUtils.cs`

## Decisions taken at build time

- `BuildUri` escapes the issuer once and reuses it, instead of testing a flag twice.

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings on both targets, with nullable warnings as errors; 2085 passed, 0 failed. No behavior changes, so
  no new test: the existing IV, issuer and subject-alternative-name tests cover the three places.
- A search for the operator under `src/` finds none.
