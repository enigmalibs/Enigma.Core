# CODE-REVIEW-5564 — [Medium] Floor RSA size, flag weak algos

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-5564-weak-choices`
**Run:** review/2026-12-27-review-fixes

**Finding:** SEC-04 · **Severity:** Medium · locations and rationale in `docs/review/2026-12-26-solution.md` § SEC-04

## Objective

`GenerateRsaKey` refuses keys below 2048 bits, and every legacy cipher and the SHA-1 OAEP option carry the warning MD5, SHA-1 and ECB already have.

## Context & constraints

- `GenerateRsaKey(512)` silently returns a factorable key. DES, 3DES, Blowfish, CAST5 and IDEA are documented in the same neutral line as AES.

## Steps

1. Throw `ArgumentOutOfRangeException` below 2048 bits; move the suite's 1024-bit use up.
2. Add a legacy, interoperability-only `<remarks>` to the five cipher factory methods and to `RsaOaepHash.Sha1`; mirror it in the guides.
3. Record the new floor in the *Unreleased* notes.

## Acceptance criteria

- Tests at 2047 (rejected), at 2048 (accepted), and at the existing non-positive values.
- Importing an existing smaller key still works, pinned by a test.
- The build has no warning and the whole suite passes.

## Out of scope

- Refusing to import or use small keys: old material must stay readable.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which exception for a non-positive size? | `ArgumentOutOfRangeException` for every size below the floor | One rule, one exception; it still derives from `ArgumentException` | Keeping two exception types for one check |
