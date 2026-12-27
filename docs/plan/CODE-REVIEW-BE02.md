# CODE-REVIEW-BE02 — [Medium] Warn on unverified GCM output

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-be02-gcm-unverified-output`
**Run:** review/2026-12-27-review-fixes

**Finding:** SEC-03 · **Severity:** Medium · locations and rationale in `docs/review/2026-12-26-solution.md` § SEC-03

## Objective

Anyone calling `DecryptAsync` in GCM mode is told that output written before a failure is unauthenticated and must be discarded.

## Context & constraints

- A GCM tag can only be checked at the end of the input, so a tampered stream throws after earlier plaintext was written. Neither the XML docs nor the guide says so, and the tamper test asserts only the exception.

## Steps

1. Document it on `IBlockCipherService.DecryptAsync` (remarks and `<exception>`) and in `docs/guides/block-ciphers.md`, with the safe pattern.
2. Add a test that pins what the output holds when a multi-buffer ciphertext is tampered with.

## Acceptance criteria

- The test shows plaintext in the output at the moment `CryptographicException` is thrown.
- XML docs and guide both carry the warning.
- The build has no warning and the whole suite passes.

## Out of scope

- Buffering the whole plaintext until the tag verifies: it would break the streaming contract and memory use for large inputs.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Document or buffer? | Document, and pin the behaviour with a test | The review's recommendation; the API is a streaming one | A buffering mode (new surface nobody asked for) |
