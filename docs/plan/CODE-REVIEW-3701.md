# CODE-REVIEW-3701 — [Medium] Validate otpauth URIs on parse

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-3701-otpauth-validation`
**Run:** review/2026-12-27-review-fixes

**Finding:** EXC-04 · **Severity:** Medium · locations and rationale in `docs/review/2026-12-26-solution.md` § EXC-04

## Objective

`ParseUri` accepts exactly what `BuildUri` can produce, and every label round-trips.

## Context & constraints

- `digits=0`, `digits=99`, a non-positive `period` and an empty account name parse today; `BuildUri` would refuse them.
- The label is unescaped before it is split on `:`, and `BuildUri` accepts colons, so an account name containing one comes back with an invented issuer. The Key URI format forbids a colon in both parts.

## Steps

1. Move the `BuildUri` checks into one private validator that both methods use: argument exceptions from `BuildUri`, `FormatException` from `ParseUri`.
2. Reject a colon in the issuer and in the account name in that validator.
3. Update the XML docs and `docs/guides/otp.md`.

## Acceptance criteria

- Tests for each out-of-range value on parse, for a colon in issuer and account name on build, and for a leftover colon on parse.
- The existing round-trip and exact-string tests pass unchanged.
- The build has no warning and the whole suite passes.

## Out of scope

- Comparing the label issuer with the `issuer` parameter: the documented precedence stays.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Reject or escape a colon in `BuildUri`? | Reject | The Key URI format forbids it even when escaped, and authenticator apps split on it | Escaping as `%3A` (still ambiguous to the reader) |
