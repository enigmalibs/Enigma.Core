# CODE-REVIEW-A1F7 — [High] Reject stale or foreign CRLs

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-a1f7-stale-foreign-crl`
**Run:** review/2026-12-27-review-fixes

**Finding:** SEC-01 · **Severity:** High · locations and rationale in `docs/review/2026-12-26-solution.md` § SEC-01

## Objective

`IsRevoked` refuses a CRL that is not current or that does not come from the certificate's issuer, and the documentation states exactly what `IsRevoked` and `ValidateChain` do and do not check.

## Context & constraints

- `X509CertificateService.IsRevoked` verifies the CRL signature only, so an expired or replayed CRL reports a revoked certificate as not revoked, and a certificate from another CA returns `false`.
- `ValidateChain` runs with revocation off by design, pinned by `RevocationTests.ValidateChain_PerformsNoRevocationCheck`, but its XML doc does not say so.

## Steps

1. Add `IsRevoked(certificatePem, crlPem, issuerCertificatePem, DateTimeOffset validationTime)`; the three-argument method calls it with the current time.
2. After the signature check, throw `CryptographicException` when `thisUpdate` is after the validation time, when `nextUpdate` is before it or absent, and when the certificate's issuer name is not the CRL's issuer name.
3. State the checks and their limits in the XML docs of both methods and in `docs/guides/certificates.md`.

## Acceptance criteria

- One test per rejection: expired, not yet valid, no `nextUpdate`, certificate from another issuer; and one showing the explicit time is honoured in both directions.
- All existing revocation tests pass unchanged.
- The build has no warning and the whole suite passes.

## Out of scope

- Delta CRLs, indirect CRLs and OCSP — documented as not interpreted, not implemented.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Return `false` or throw for an unusable CRL? | Throw `CryptographicException` | "Cannot tell" must not read as "not revoked"; same contract as a bad CRL signature | Returning `true` (lies about the certificate) |
| A CRL with no `nextUpdate`? | Reject | RFC 5280 requires the field, and a list that never expires can be replayed forever | Accepting it (leaves the replay hole open) |
| How to tie certificate and CRL? | Compare issuer names | A CA may sign CRLs with a different key than its certificates (RFC 5280), so a key comparison would reject valid setups | Verifying the certificate with the CRL signer's key |
