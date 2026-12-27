# CODE-REVIEW-D5A5 — [Medium] Pin the PKCS#12 protection

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-d5a5-pkcs12-profile`
**Run:** review/2026-12-27-review-fixes

**Finding:** SEC-02 · **Severity:** Medium · locations and rationale in `docs/review/2026-12-26-solution.md` § SEC-02

## Objective

`ExportPkcs12` protects the key and the certificates with a pinned modern profile, checked by a test and stated in the guide.

## Context & constraints

- `new Pkcs12StoreBuilder().Build()` leaves every algorithm to BouncyCastle's defaults, which the review could not verify.
- Planning-time check of 2.7.0: the builder has `SetKeyAlgorithm` and `SetCertAlgorithm` overloads that take a PRF, but the iteration count is a private constant (1 024) and there is no setter for the integrity MAC.

## Steps

1. Confirm the current defaults by parsing an exported archive.
2. Pin AES-256-CBC with HMAC-SHA256 for both bags in `X509CertUtils.ExportPkcs12`.
3. Test the algorithms by parsing an exported archive; state the profile, its 1 024-iteration limit and the compatibility consequence in the guide.

## Acceptance criteria

- The test asserts PBES2 / PBKDF2-HMAC-SHA256 / AES-256-CBC on the key bag and the certificate bag.
- Archives written by earlier versions still import (existing import tests, plus one with the legacy profile).
- The build has no warning and the whole suite passes.

## Out of scope

- Hand-building the archive to raise the iteration count or change the MAC: recorded as a follow-up.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Pin on the builder or hand-build the archive? | Pin on the builder | It is the recommendation and removes 3DES and RC2; the guide says the remaining limit plainly | Hand-assembling PKCS#12 (a lot of security-sensitive code for one parameter) |
