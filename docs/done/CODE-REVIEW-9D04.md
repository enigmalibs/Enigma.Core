# CODE-REVIEW-9D04 — [Low] Drop unused internal interfaces — DONE

**Branch:** `review/code-review-9d04-drop-internal-interfaces`
**Plan:** `docs/plan/CODE-REVIEW-9D04.md` · finding SOLID-04

## Summary

The block cipher internals no longer carry interfaces that nothing could substitute. `BlockCipherEngineFactory` and
`BlockCipherParametersFactory` are internal static classes called directly.

## Files touched

- Modified: `src/Enigma.Core/Symmetric/BlockCiphers/{BlockCipherEngineFactory,BlockCipherParametersFactory}.cs`,
  `src/Enigma.Core/Symmetric/BlockCiphers/{BlockCipherService,BlockCipherServiceFactory}.cs`
- Deleted: `src/Enigma.Core/Symmetric/BlockCiphers/{IBlockCipherEngineFactory,IBlockCipherParametersFactory}.cs`

## Decisions taken at build time

- None beyond the plan.

## Deviations & follow-ups

- None. The third interface of the finding went with CODE-REVIEW-C16C; no internal interface is left under `src/`.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2068 passed, 0 failed; no test file changed.
