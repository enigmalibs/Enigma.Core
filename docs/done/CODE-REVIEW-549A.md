# CODE-REVIEW-549A — [Medium] Check issuance inputs agree — DONE

**Branch:** `review/code-review-549a-issuance-inputs`
**Plan:** `docs/plan/CODE-REVIEW-549A.md` · finding EXC-05

## Summary

`IssueCertificate` refuses an issuer key that does not belong to the issuer certificate and an issuer certificate that
is not a CA. It and `GenerateSelfSignedCertificate` refuse a validity period that does not end after it starts. The
mistake is now reported where it is made, not later as a bare `false` from `ValidateChain`.

## Files touched

- Modified: `src/Enigma.Core/Certificates/{X509CertificateService,X509CertUtils,IX509CertificateService}.cs`,
  `tests/Enigma.Core.UnitTests/Certificates/IssueCertificateTests.cs`, `docs/guides/certificates.md`,
  `RELEASENOTES.md`

## Decisions taken at build time

- An issuer certificate whose key algorithm BouncyCastle does not know counts as a key mismatch. Decoding such a key
  raises a BouncyCastle type (`SecurityUtilityException`) that must not escape; a test covers it.

## Deviations & follow-ups

- No fixture needed correcting: every existing test already issues from a CA certificate with its own key.
- Not checked, as planned: the issuer's path length and its key usage.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2008 passed, 0 failed (6 new cases).
