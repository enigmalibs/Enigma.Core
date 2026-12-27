# CODE-REVIEW-5BA6 — [Medium] Drop the end-of-life net8.0

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-5ba6-drop-net80`
**Run:** review/2026-12-27-review-fixes

**Finding:** STYLE-01 · **Severity:** Medium · locations and rationale in `docs/review/2026-12-26-solution.md` § STYLE-01

## Objective

The library targets `netstandard2.0;net10.0` and the tests `net10.0`; no end-of-life runtime is needed to build or test.

## Context & constraints

- .NET 8 left support on 2026-11-10. On this machine the net8.0 test leg exits 150 (runtime not installed), so `dotnet test` exits 1 over a green suite.
- Consumers on .NET 8 resolve the `netstandard2.0` asset, which has the same public surface.

## Steps

1. Update both csproj files (and the comments that explain the test TFMs).
2. Update the target lists in `CLAUDE.md`, `README.md` where stated, and `docs/RELEASE.md`.
3. Open an *Unreleased* section in `RELEASENOTES.md` and announce the dropped asset there.

## Acceptance criteria

- `dotnet build` is warning-free and `dotnet test --solution Enigma.Core.slnx` exits 0.
- No live document still lists `net8.0` as a target (release history and migration notes are left as history).
- The build has no warning and the whole suite passes.

## Out of scope

- A version bump and the packaged `<PackageReleaseNotes>`, which describe 2.0.0 — both belong to the release item.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Defer to "the next release" as the review suggests? | Do it now, unreleased | The request is to fix every finding, and nothing ships until a release item bumps the version | Leaving the finding open |
| Where do the consumer-facing notes go? | An *Unreleased* section at the top of `RELEASENOTES.md` | Later items add their breaking changes to the same place, so the release has them collected | Only in the done docs (easily missed at release time) |
