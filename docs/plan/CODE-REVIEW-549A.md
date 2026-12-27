# CODE-REVIEW-549A — [Medium] Check issuance inputs agree

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-549a-issuance-inputs`
**Run:** review/2026-12-27-review-fixes

**Finding:** EXC-05 · **Severity:** Medium · locations and rationale in `docs/review/2026-12-26-solution.md` § EXC-05

## Objective

Certificate issuance refuses inputs that can only produce a certificate that never validates.

## Context & constraints

- `IssueCertificate` does not check that the issuer key belongs to the issuer certificate or that the certificate is a CA, and neither method checks the validity period. The mistake surfaces later as a bare `false` from `ValidateChain`.

## Steps

1. Before signing, throw `ArgumentException` when `notAfter` is not later than `notBefore` (both generation methods), when the issuer key's public half differs from the issuer certificate's key, and when the issuer certificate has no CA basic constraint.
2. Document each rejection in the XML docs and the certificates guide.

## Acceptance criteria

- One test per rejection, asserting the parameter name.
- Fixtures that issued from a non-CA certificate are corrected, with no behavioural assertion dropped.
- The build has no warning and the whole suite passes.

## Out of scope

- Path-length and key-usage consistency of the issuer: not part of the finding.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which parameter does a key mismatch name? | `issuerPrivateKey` | The certificate is the stated identity; the key is what fails to match it | `issuerCertificatePem` |
