# CODE-REVIEW-668F — [Low] Remove unexplained null-forgiving

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-668f-null-forgiving`
**Run:** review/2026-12-27-review-fixes

**Finding:** STYLE-03 · **Severity:** Low · locations and rationale in `docs/review/2026-12-26-solution.md` § STYLE-03

## Objective

No `!` in the library stands without a guarantee the compiler can see.

## Context & constraints

- Six uses rely on a guard elsewhere: three `iv!`, two `parameters.Issuer!`, one `ToString()!`.

## Steps

1. `[NotNull]` on the `iv` parameter of `RequireIv`; a property pattern for the issuer in `BuildUri`; `?? string.Empty` in the SAN reader.

## Acceptance criteria

- No null-forgiving operator remains under `src/`; build and suite are clean.
- The build has no warning and the whole suite passes.

## Out of scope

- Test code, where `null!` is how null guards are exercised.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Comment the `!` or remove it? | Remove it | A comment does not survive a refactor; flow analysis does | Adding a justification comment to each |
