# CODE-REVIEW-320F — [Low] Share the BouncyCastle guard walk

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-320f-shared-isolation-guard`
**Run:** review/2026-12-27-review-fixes

**Finding:** TEST-03 · **Severity:** Low · locations and rationale in `docs/review/2026-12-26-solution.md` § TEST-03

## Objective

The reflection walk behind the BouncyCastle isolation guard exists once.

## Context & constraints

- Twelve test classes each carry a copy of `IsExposed`, `ReferencedTypes` and `Check`.

## Steps

1. Move the walk to `tests/Enigma.Core.UnitTests/Infrastructure/`, with an optional namespace filter.
2. Reduce each module test to its sanity asserts and one call.

## Acceptance criteria

- The number of guard tests is unchanged and each still asserts it inspected a non-empty set of types.
- The helper is shown to detect a violation, using a test-only type that exposes a BouncyCastle type.
- The build has no warning and the whole suite passes.

## Out of scope

- Widening the walk to attributes or generic constraints.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Delete the per-module tests, which are subsets? | Keep them | They name the failing module and carry its sanity asserts | Keeping only the assembly-wide test |
