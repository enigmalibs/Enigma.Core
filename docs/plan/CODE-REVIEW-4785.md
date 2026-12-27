# CODE-REVIEW-4785 — [Medium] Contain BouncyCastle exceptions

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-4785-contain-bc-exceptions`
**Run:** review/2026-12-27-review-fixes

**Finding:** EXC-02 · **Severity:** Medium · locations and rationale in `docs/review/2026-12-26-solution.md` § EXC-02

## Objective

No BouncyCastle exception type leaves `IPaddingService.Unpad` or `IEncodingService.Decode`, and each has one documented failure contract.

## Context & constraints

- `PaddingService.Unpad` lets `InvalidCipherTextException` through; `HexService` and `Base64Service` let through whatever BouncyCastle throws, while `Base32Service` throws `FormatException`.
- The isolation guard inspects signatures only, so it cannot catch this.

## Steps

1. Establish by test what BouncyCastle 2.7.0 throws for corrupt padding and for invalid Hex and Base64 text.
2. Rethrow as `CryptographicException` from `Unpad` and as `FormatException` from the two decoders, keeping the original as inner exception.
3. Add `<exception>` tags on both interface members and update the padding and encoding guides.

## Acceptance criteria

- Corrupt padding raises `CryptographicException` for every scheme that can detect it; an invalid character and an odd or truncated length raise `FormatException` for Hex and Base64.
- Whitespace tolerance and every round-trip test are unchanged.
- The build has no warning and the whole suite passes.

## Out of scope

- Failure modes unrelated to this mapping (short reads, mid-stream cancellation): item TEST-01.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One contract or one per encoder? | `FormatException` for all three | It is what Base32 and the BCL already do | `ArgumentException` (reads as a caller bug, not bad data) |
