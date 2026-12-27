# CODE-REVIEW-D5A5 — [Medium] Pin the PKCS#12 protection — DONE

**Branch:** `review/code-review-d5a5-pkcs12-profile`
**Plan:** `docs/plan/CODE-REVIEW-D5A5.md` · finding SEC-02

## Summary

`ExportPkcs12` protects both the key and the certificates with AES-256-CBC and PBKDF2-HMAC-SHA256. Until now it left
the choice to BouncyCastle, whose defaults turned out to be SHA-1/3DES for the key and SHA-1/40-bit RC2 for the
certificates. The interface and the guide state the profile, its limits and the compatibility consequence.

## Files touched

- Modified: `src/Enigma.Core/Certificates/{X509CertUtils,IX509CertificateService}.cs`,
  `tests/Enigma.Core.UnitTests/Certificates/{Pkcs12Tests,TestPkcs12Builder}.cs`, `docs/guides/certificates.md`,
  `RELEASENOTES.md`

## Decisions taken at build time

- Listed under *Breaking changes*: older software can no longer open the archives.

## Deviations & follow-ups

- **Follow-up:** the archive still uses 1 024 PBKDF2 iterations and a SHA-1 integrity MAC, both fixed inside
  BouncyCastle's `Pkcs12Store`. Raising them means assembling the archive by hand, or an upstream change. Until then
  the guide asks for a long random password.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2031 passed, 0 failed (2 new tests: the exported profile, and importing a 3DES/RC2 archive).
- Probe of BouncyCastle 2.7.0: OpenSSL 3 refuses an archive with the old defaults (`RC2-40-CBC` unsupported) and reads
  one with the pinned profile; .NET's own loader reads both.
