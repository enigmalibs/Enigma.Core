# CODE-REVIEW-A3BD — [Medium] Move tests to xunit.v3 4.x

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-a3bd-xunit-4`
**Run:** review/2026-12-27-review-fixes

**Finding:** TEST-02 · **Severity:** Medium · locations and rationale in `docs/review/2026-12-26-solution.md` § TEST-02

## Objective

The test project runs on `xunit.v3` 4.x with `Microsoft.Testing.Extensions.CodeCoverage`, and a coverage run actually produces a report.

## Context & constraints

- `coverlet.collector` is a VSTest data collector; `global.json` runs the suite on Microsoft.Testing.Platform, which does not host it.
- Latest stable on nuget.org at planning time: `xunit.v3` 4.0.4, `Microsoft.Testing.Extensions.CodeCoverage` 18.12.0.

## Steps

1. Bump `xunit.v3` and swap the coverage package in `Directory.Packages.props` and the test csproj; correct the comment.
2. Fix whatever the 4.x analyzers report (warnings are errors here).
3. Update `CLAUDE.md` *Build & test*, with the coverage command.

## Acceptance criteria

- The whole suite passes with the same test count as the baseline.
- A coverage run writes a non-empty Cobertura file covering `Enigma.Core`.
- The build has no warning and the whole suite passes.

## Out of scope

- A coverage threshold or a CI pipeline: the repository has neither.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which versions? | The latest stable of each | House rule is xunit.v3 4.x; no reason to pin older | Staying on 3.2.2 with only the coverage package changed |
