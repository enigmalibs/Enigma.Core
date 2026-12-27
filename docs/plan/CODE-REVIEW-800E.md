# CODE-REVIEW-800E — [Low] Fix argument exception details

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-800e-argument-details`
**Run:** review/2026-12-27-review-fixes

**Finding:** EXC-06 · **Severity:** Low · locations and rationale in `docs/review/2026-12-26-solution.md` § EXC-06

## Objective

Argument exceptions name the real parameter and describe the real problem.

## Context & constraints

- `PaddingService` reports an invalid length with no parameter name and an unsupported scheme as the private field `_scheme`; a malformed public-key PEM is reported as "The private-key PEM is malformed."
- The fourth location, `X509CertUtils.DerivePublicKey`, is deleted by SOLID-01.

## Steps

1. Pass `nameof(data)`; validate the scheme in the constructor and throw `ArgumentOutOfRangeException` for `scheme`.
2. Have `PemEnvelope.ReadMappingFailures` take the key kind from its caller for the message.

## Acceptance criteria

- Tests assert the parameter name and that a malformed public-key PEM does not mention a private key.
- The build has no warning and the whole suite passes.

## Out of scope

- Rewording messages the finding does not list.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Test the scheme guard? | No direct test | The constructor is internal and only the factory calls it, with defined values | Adding `InternalsVisibleTo` for one check |
