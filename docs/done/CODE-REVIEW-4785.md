# CODE-REVIEW-4785 — [Medium] Contain BouncyCastle exceptions — DONE

**Branch:** `review/code-review-4785-contain-bc-exceptions`
**Plan:** `docs/plan/CODE-REVIEW-4785.md` · finding EXC-02

## Summary

`IPaddingService.Unpad` reports corrupt padding as `CryptographicException`, and all three `IEncodingService.Decode`
implementations report invalid text as `FormatException`. Both contracts are documented on the interfaces and in the
guides.

Probed on BouncyCastle 2.7.0: `PadCount` throws `InvalidCipherTextException` for every scheme; `Hex.Decode` throws
`IOException` for a bad character and `IndexOutOfRangeException` for an odd length or a non-ASCII character;
`Base64.Decode` already throws `FormatException`.

## Files touched

- Modified: `src/Enigma.Core/Padding/{IPaddingService,PaddingService}.cs`,
  `src/Enigma.Core/Encoding/{IEncodingService,HexService}.cs`,
  `tests/Enigma.Core.UnitTests/Padding/PaddingServiceFactoryTests.cs`,
  `tests/Enigma.Core.UnitTests/Encoding/{HexServiceTests,Base64ServiceTests}.cs`,
  `docs/guides/{padding,encoding}.md`, `RELEASENOTES.md`

## Decisions taken at build time

- `Unpad` also rejects a padding length larger than one block. BouncyCastle checks it against the whole array only,
  so 17 bytes of valid-looking PKCS#7 padding used to be removed from 16-byte blocks. No scheme can produce that.

## Deviations & follow-ups

- `Base64Service` has no `catch`: it would be dead code. Tests pin its behaviour instead.
- The original exception is kept as inner exception, so its BouncyCastle type is still visible there by design.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 1981 passed, 0 failed (24 new cases).
