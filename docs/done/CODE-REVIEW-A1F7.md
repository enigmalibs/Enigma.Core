# CODE-REVIEW-A1F7 — [High] Reject stale or foreign CRLs — DONE

**Branch:** `review/code-review-a1f7-stale-foreign-crl`
**Plan:** `docs/plan/CODE-REVIEW-A1F7.md` · finding SEC-01

## Summary

`IsRevoked` now refuses a CRL that cannot answer the question: expired, not yet valid, without `nextUpdate`, or
issued under another name than the certificate's issuer. Each case throws `CryptographicException`, like a bad CRL
signature, where it used to return `false`. A new overload takes the time at which the CRL must be current. The XML
docs and the guide state what `IsRevoked` and `ValidateChain` do not check.

## Files touched

- Modified: `src/Enigma.Core/Certificates/{IX509CertificateService,X509CertificateService,X509CertUtils}.cs`,
  `tests/Enigma.Core.UnitTests/Certificates/{RevocationTests,TestCrlBuilder}.cs`,
  `docs/guides/certificates.md`, `RELEASENOTES.md`

## Decisions taken at build time

- The bounds are inclusive: a CRL is current at exactly `thisUpdate` and exactly `nextUpdate`.
- Checks run in the order signature, currency, issuer, so a forged CRL is always reported as forged.

## Deviations & follow-ups

- The overload is a new member on a public interface, which breaks implementers. Recorded under *Breaking changes*
  in the *Unreleased* notes.
- Documentation sweep: `docs/guides/certificates.md` (revocation section) updated.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; net10.0 1957 passed, 0 failed (5 new tests: one per rejection, one for the explicit time).
- All eight existing revocation tests pass unchanged.
