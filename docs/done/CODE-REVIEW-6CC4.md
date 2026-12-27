# CODE-REVIEW-6CC4 — [Medium] Split the certificate interface — DONE

**Branch:** `review/code-review-6cc4-split-certificate-interface`
**Plan:** `docs/plan/CODE-REVIEW-6CC4.md` · finding SOLID-02

## Summary

`IX509CertificateService` is now the combination of four public role interfaces: `IX509CertificateIssuer`,
`IX509CertificateValidator`, `IX509CertificateInspector` and `IX509CertificateConverter`. Consumers can depend on the
one they use; code that calls the service compiles unchanged.

## Files touched

- Created: `src/Enigma.Core/Certificates/IX509Certificate{Issuer,Validator,Inspector,Converter}.cs`
- Modified: `src/Enigma.Core/Certificates/IX509CertificateService.cs`,
  `tests/Enigma.Core.UnitTests/Certificates/X509CertificateServiceFactoryTests.cs`, `docs/guides/certificates.md`,
  `RELEASENOTES.md`

## Decisions taken at build time

- `IsCertificateSigningRequestValid` belongs to the issuer role: it is the check an issuer makes on a request, not a
  statement about a certificate.

## Deviations & follow-ups

- Source compatible, not binary compatible: the members moved to other interfaces, so callers must be recompiled. The
  release note says so.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2037 passed, 0 failed (1 new test); no existing test changed.
- An exported-API comparison shows the 12 members on the roles with unchanged signatures, and no other difference.
