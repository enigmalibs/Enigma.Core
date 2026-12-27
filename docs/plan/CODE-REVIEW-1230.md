# CODE-REVIEW-1230 — [Low] Name extensions by receiver type

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-1230-extension-class-names`
**Run:** review/2026-12-27-review-fixes

**Finding:** STYLE-02 · **Severity:** Low · locations and rationale in `docs/review/2026-12-26-solution.md` § STYLE-02

## Objective

One extension class per receiver type: `StreamExtensions`, `ByteArrayExtensions`, `StringExtensions`.

## Context & constraints

- Nine public classes extend `Stream`, and `EncodingExtensions` mixes a `byte[]` and a `string` block.

## Steps

1. Make the nine files one `public static partial class StreamExtensions`; split `EncodingExtensions` in two files.
2. Update the extensions guide and the *Unreleased* notes (binary rename).

## Acceptance criteria

- Every caller using extension syntax compiles unchanged; the assembly exports exactly the three names in that namespace.
- The build has no warning and the whole suite passes.

## Out of scope

- Forwarding shims for the old names: extension syntax never mentions them.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Defer to the next major as the review suggests? | Do it now, unreleased | The run already contains breaking changes, so the next release is a major | Leaving it open |
