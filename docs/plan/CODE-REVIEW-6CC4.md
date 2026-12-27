# CODE-REVIEW-6CC4 — [Medium] Split the certificate interface

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-6cc4-split-certificate-interface`
**Run:** review/2026-12-27-review-fixes

**Finding:** SOLID-02 · **Severity:** Medium · locations and rationale in `docs/review/2026-12-26-solution.md` § SOLID-02

## Objective

A consumer can depend on only the certificate role it uses, and existing code compiles unchanged.

## Context & constraints

- `IX509CertificateService` covers issuance, validation, inspection and format conversion in one public interface.

## Steps

1. Add `IX509CertificateIssuer`, `IX509CertificateValidator`, `IX509CertificateInspector` and `IX509CertificateConverter`, moving each member with its XML docs.
2. Make `IX509CertificateService` the composite that inherits all four and declares nothing itself.
3. Show role-based registration in the certificates guide.

## Acceptance criteria

- Every existing test compiles and passes unchanged.
- A test asserts that the composite declares no member of its own and that the four roles together carry the full former surface.
- The build has no warning and the whole suite passes.

## Out of scope

- Factory methods per role: the composite converts implicitly to each role.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Three interfaces or four? | Four | The finding names four roles, and inspection alone needs no key or PKCS#12 member | A combined reader/converter |
