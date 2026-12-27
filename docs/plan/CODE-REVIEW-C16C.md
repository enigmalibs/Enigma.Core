# CODE-REVIEW-C16C — [Medium] Merge copy-pasted variants

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-c16c-merge-variants`
**Run:** review/2026-12-27-review-fixes

**Finding:** SOLID-01 · **Severity:** Medium · locations and rationale in `docs/review/2026-12-26-solution.md` § SOLID-01

## Objective

Each pair of copy-pasted implementations becomes one parameterised implementation.

## Context & constraints

- Pairs left after ASYNC-01 merged the cipher loops: the two CRC services, the two PQC PEM services, the two `PaddingScheme` mappings, and `X509CertUtils.DerivePublicKey` versus `RsaKey.BcPublicKey`.

## Steps

1. One internal CRC engine owning buffers, values and big-endian output; `Crc16Service` and `Crc32Service` stay public as thin shells.
2. One internal padding mapper used by `PaddingService` and the block cipher.
3. One generic internal PQC PEM codec used by both PEM services.
4. Delete `DerivePublicKey` and use `RsaKey.BcPublicKey`.

## Acceptance criteria

- No public type, member or documented exception changes; the whole suite passes without editing an assertion.
- Each mapping or loop named by the finding exists once.
- The build has no warning and the whole suite passes.

## Out of scope

- Merging the public PQC interfaces or CRC classes: that would break callers for no gain.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Keep `Crc16Service` / `Crc32Service`? | Yes, as shells | They are public types | Removing them (breaking) |
| How to share the PQC PEM code? | A generic codec configured with the family's delegates | BouncyCastle's ML-DSA and ML-KEM types share no useful base beyond the key parameter | A base class (would appear on the public surface) |
