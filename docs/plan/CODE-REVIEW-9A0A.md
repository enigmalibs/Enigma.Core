# CODE-REVIEW-9A0A — [Low] Copy data in NoPaddingService

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-9a0a-nopadding-copy`
**Run:** review/2026-12-27-review-fixes

**Finding:** SOLID-03 · **Severity:** Low · locations and rationale in `docs/review/2026-12-26-solution.md` § SOLID-03

## Objective

`NoPaddingService` returns a new array, as `IPaddingService` promises.

## Context & constraints

- Clearing the returned buffer through the interface silently clears the caller's input; one test pins the aliasing with `Assert.Same`.

## Steps

1. Return a copy from `Pad` and `Unpad`; flip the test to equal content and `Assert.NotSame`.
2. Correct the class docs and add the change to the *Unreleased* notes.

## Acceptance criteria

- Mutating the result leaves the input untouched, for both methods.
- The build has no warning and the whole suite passes.

## Out of scope

- The other padding services, which already return new arrays.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Fix the behaviour or the documentation? | The behaviour | A contract that depends on the implementation is the actual hazard in a crypto library | Rewording `<returns>` (keeps the trap) |
