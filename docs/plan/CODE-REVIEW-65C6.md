# CODE-REVIEW-65C6 — [Low] Key factories by algorithm enum

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-65c6-enum-keyed-factories`
**Run:** review/2026-12-27-review-fixes

**Finding:** SOLID-06 · **Severity:** Low · locations and rationale in `docs/review/2026-12-26-solution.md` § SOLID-06

## Objective

A new algorithm extends an enum instead of a public factory interface.

## Context & constraints

- Five factory interfaces have one method per algorithm, and `netstandard2.0` has no default interface members, so every addition breaks implementers.

## Steps

1. Give each of the five factories one `Create(<algorithm>, …)` member and its enum: `BlockCipherAlgorithm`, `StreamCipherAlgorithm`, `DigestAlgorithm`, `HmacAlgorithm`, `ChecksumAlgorithm`.
2. Turn the named methods into extension members over the interface, in the same namespace, with their XML docs.
3. Update `CLAUDE.md`, the guides and the *Unreleased* notes.

## Acceptance criteria

- Every existing call site compiles unchanged.
- Tests cover every enum value, check that each named method equals its enum call, and reject an undefined value with `ArgumentOutOfRangeException`.
- The build has no warning and the whole suite passes.

## Out of scope

- The padding, encoding, OTP, key-derivation and PQC factories: the finding does not list them.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Keep the named methods on the interface too? | No, extensions only | Leaving them there keeps the interface growing, which is the finding | Adding `Create` beside them |
| Name of the hash enum? | `DigestAlgorithm` | `HashAlgorithm` collides with `System.Security.Cryptography.HashAlgorithm`, which callers import for `CryptographicException` | `HashAlgorithm` |
