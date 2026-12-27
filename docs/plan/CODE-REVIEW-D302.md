# CODE-REVIEW-D302 — [Medium] Make cipher I/O truly async

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-d302-cipher-pump`
**Run:** review/2026-12-27-review-fixes

**Finding:** ASYNC-01 · **Severity:** Medium · locations and rationale in `docs/review/2026-12-26-solution.md` § ASYNC-01

## Objective

Block and stream cipher operations perform only awaited I/O on the caller's streams, and the final flush covers the last block.

## Context & constraints

- Both services go through BouncyCastle's `CipherStream`, which reads and writes synchronously and writes the last block from `Dispose`, after the awaited flush — and also when the operation failed or was cancelled.
- The four near-identical pump loops are the cipher half of SOLID-01.

## Steps

1. Add one internal pump that drives `IBufferedCipher` directly: read, `ProcessBytes` into a pooled buffer, awaited write, then `DoFinal`, awaited write, flush.
2. Use it from both services; delete `NonDisposingStreamWrapper`.
3. Keep the exception mapping, the pooled-buffer clearing and the progress meaning (input bytes on encrypt, output bytes on decrypt).

## Acceptance criteria

- A stream that throws on any synchronous `Read`, `Write` or `Flush` works in both directions for every mode and for the stream ciphers.
- The last awaited flush happens after the last write; a cancelled encryption writes no final block.
- All known-answer, lifetime, size and progress tests pass unchanged.
- The build has no warning and the whole suite passes.

## Out of scope

- Changing what decrypt progress reports, although input bytes would be simpler: it is observable behaviour nobody asked to change.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Fix `CipherStream` usage or replace it? | Replace it with a direct pump | It has no asynchronous path, so wrapping it cannot fix the finding | `Task.Run` around the synchronous calls (hides the blocking, does not remove it) |
