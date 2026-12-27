# CODE-REVIEW-4F88 — [Medium] Test the untested failure modes

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-4f88-failure-mode-tests`
**Run:** review/2026-12-27-review-fixes

**Finding:** TEST-01 · **Severity:** Medium · locations and rationale in `docs/review/2026-12-26-solution.md` § TEST-01

## Objective

Every failure mode the review lists as untested has a test that pins its exact exception type.

## Context & constraints

- Corrupt padding, invalid Hex/Base64 text and out-of-range URI values are covered by EXC-02 and EXC-04; what remains is short reads and cancellation in the middle of a stream.
- The existing cancellation tests cancel before the call, so the per-buffer checks are never reached.

## Steps

1. A short read for each `Read*` extension, sync and async, asserting `IOException`.
2. For each streaming service (block and stream ciphers both ways, hash, HMAC, checksum), cancel from the progress callback after the first buffer.
3. Check the finding's list against the tests EXC-02 and EXC-04 added and fill any gap.

## Acceptance criteria

- Each location in the finding is reached by at least one failure-mode test.
- The mid-stream tests assert that exactly one buffer was reported before the cancellation.
- The build has no warning and the whole suite passes.

## Out of scope

- A coverage threshold.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Drive cancellation by time or by progress? | From the progress callback | Deterministic: no sleep and no race | `CancelAfter` (flaky) |
