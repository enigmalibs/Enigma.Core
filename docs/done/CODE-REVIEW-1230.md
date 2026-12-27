# CODE-REVIEW-1230 — [Low] Name extensions by receiver type — DONE

**Branch:** `review/code-review-1230-extension-class-names`
**Plan:** `docs/plan/CODE-REVIEW-1230.md` · finding STYLE-02

## Summary

Extension classes are named after the type they extend: the nine `StreamExtensions<Type>` classes are one partial
`StreamExtensions`, and `EncodingExtensions` is split into `ByteArrayExtensions` and `StringExtensions`.

## Files touched

- Created: `src/Enigma.Core/Extensions/{StreamExtensions,ByteArrayExtensions,StringExtensions}.cs`,
  `tests/Enigma.Core.UnitTests/Extensions/ExtensionClassNameTests.cs`
- Modified: the nine `src/Enigma.Core/Extensions/StreamExtensions.*.cs`,
  `tests/Enigma.Core.UnitTests/Extensions/{EncodingExtensionsTests,EncodingExtensionsRoundTripTests}.cs` (comments),
  `docs/guides/extensions.md`, `CLAUDE.md`, `RELEASENOTES.md`
- Deleted: `src/Enigma.Core/Extensions/EncodingExtensions.cs`

## Decisions taken at build time

- The explanation of the UTF-8 default moved from a code comment to the class documentation, where callers see it.

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2085 passed, 0 failed (1 new test: the namespace exports exactly the three classes). No caller
  changed.
- Exported API compared before and after: only the class names differ.
