# CODE-REVIEW-0687 — [Low] Cut stream helper allocations

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-0687-stream-allocations`
**Run:** review/2026-12-27-review-fixes

**Finding:** PERF-01 · **Severity:** Low · locations and rationale in `docs/review/2026-12-26-solution.md` § PERF-01

## Objective

Reading or writing a primitive no longer allocates an array per call.

## Context & constraints

- Every typed stream extension allocates a 1- to 8-byte array; the ISO 10126 half of the finding is closed by SOLID-05.
- `BinaryPrimitives` and `Span` are not available to this library on `netstandard2.0` without a new package.

## Steps

1. Add one internal little-endian helper: `stackalloc` on net10.0, a pooled buffer on `netstandard2.0` and on every async path.
2. Make the typed extensions one-line calls to it; guard the stream there.

## Acceptance criteria

- Byte layouts are unchanged (existing tests), including against a stream that returns one byte at a time.
- A test measures zero allocated bytes for the synchronous round trip on net10.0.
- The build has no warning and the whole suite passes.

## Out of scope

- Adding `System.Memory` for `netstandard2.0`.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Per-type code or one helper? | One helper over `ulong` and a size | It also removes the repetition across nine files | `BinaryPrimitives` calls repeated in every method |
