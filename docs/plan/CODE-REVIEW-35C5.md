# CODE-REVIEW-35C5 — [Medium] Guard stream extension inputs

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-35c5-guard-stream-extensions`
**Run:** review/2026-12-27-review-fixes

**Finding:** EXC-03 · **Severity:** Medium · locations and rationale in `docs/review/2026-12-26-solution.md` § EXC-03

## Objective

The public byte, length-value and tag-length-value stream extensions reject bad arguments up front, before a single byte is written.

## Context & constraints

- A null `bytes`/`value` raises `NullReferenceException`, a negative `count` raises `OverflowException`, and `WriteTagLengthValue` writes its tag before the null value fails.

## Steps

1. Add guard clauses first in each listed method: `ArgumentNullException` for the stream and for `bytes`/`value`, `ArgumentOutOfRangeException` for a negative `count`.
2. Document them with `<exception>` tags.

## Acceptance criteria

- One test per guard, sync and async, asserting the exact type and parameter name.
- A rejected `WriteLengthValue` / `WriteTagLengthValue` leaves the stream empty.
- The build has no warning and the whole suite passes.

## Out of scope

- The typed primitive methods (`WriteInt`, …): they take values, and their stream guard comes with the shared helper of PERF-01.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Where do async guards throw? | Inside the returned task | Same as every other async method in the library | Splitting each method into a sync guard plus a local async function |
