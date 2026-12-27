# CODE-REVIEW-7BE3 — [Low] Clean up stale leftovers

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-7be3-stale-leftovers`
**Run:** review/2026-12-27-review-fixes

**Finding:** STYLE-04 · **Severity:** Low · locations and rationale in `docs/review/2026-12-26-solution.md` § STYLE-04

## Objective

No unused member and no comment describing an earlier stage of the project.

## Context & constraints

- `CrcParameters.Name` is never read; `Directory.Packages.props` describes a skeleton stage; `CsvData` calls `HexService` a stub; `CLAUDE.md` lists `CryptoDefaults` under `Utils/`.

## Steps

1. Delete `CrcParameters.Name`; correct the three comments.
2. Re-check the `CLAUDE.md` layout against the tree after the earlier items.

## Acceptance criteria

- Every statement the finding lists is now true, or gone.
- The build has no warning and the whole suite passes.

## Out of scope

- A wider documentation review.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Delete `Name` or start using it? | Delete it | No message needs it, and the variant is documented on its field | Inventing a diagnostic to justify it |
