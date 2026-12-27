# CODE-REVIEW-9D04 — [Low] Drop unused internal interfaces

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-9d04-drop-internal-interfaces`
**Run:** review/2026-12-27-review-fixes

**Finding:** SOLID-04 · **Severity:** Low · locations and rationale in `docs/review/2026-12-26-solution.md` § SOLID-04

## Objective

The block cipher internals have no single-implementation interface that nothing can substitute.

## Context & constraints

- `IBlockCipherEngineFactory` and `IBlockCipherParametersFactory` are internal, `new`-ed in place and unreachable from tests; the padding one is removed by SOLID-01.

## Steps

1. Delete the interfaces and turn the implementations into internal static classes called directly.

## Acceptance criteria

- No internal interface remains under `Symmetric/BlockCiphers/`; the suite passes unchanged.
- The build has no warning and the whole suite passes.

## Out of scope

- Adding a seam through an internal constructor: nothing needs one.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Drop the interfaces or inject them? | Drop them | The classes are stateless mappings with nothing to substitute | Constructor injection (a seam with no user) |
