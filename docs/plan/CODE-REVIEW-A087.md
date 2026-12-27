# CODE-REVIEW-A087 — [High] Map wrong passphrase failures

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-a087-wrong-passphrase`
**Run:** review/2026-12-27-review-fixes

**Finding:** EXC-01 · **Severity:** High · locations and rationale in `docs/review/2026-12-26-solution.md` § EXC-01

## Objective

A wrong passphrase on an encrypted private-key PEM always surfaces as `CryptographicException`, never as the `ArgumentException` that means "malformed PEM".

## Context & constraints

- `src/Enigma.Core/Internal/PemEnvelope.cs` `ReadEncryptedPrivateKey` is the single PBES2 read path, used by `RsaKey`, `MLDsaPemService` and `MLKemPemService`.
- Reproduced at planning time against BouncyCastle 2.7.0: of 300 000 wrong passphrases, 1 154 (0.38 %) passed the PKCS#7 padding check and raised a bare `ArgumentException`; all others raised `InvalidCipherTextException`. The traditional OpenSSL path never misreports (100 000 attempts: `InvalidCipherTextException` or `PemException`, both already mapped).

## Steps

1. In `ReadEncryptedPrivateKey`, wrap the `PrivateKeyInfoFactory.CreatePrivateKeyInfo(password, …)` call alone and turn `ArgumentException`, `InvalidCastException` and `IOException` into `CryptographicException(DecryptionFailedMessage, ex)`.
2. Commit a PBES2 fixture PEM with a very low iteration count and add a regression test looping over 2 000 wrong passphrases.

## Acceptance criteria

- Every one of the 2 000 wrong passphrases raises exactly `CryptographicException`; the test fails without the fix.
- A structurally malformed `ENCRYPTED PRIVATE KEY` envelope still raises `ArgumentException` naming the parameter (existing tests).
- The build has no warning and the whole suite passes.

## Out of scope

- The four wrong-password tests the review lists: they are correct, and stop being flaky once the product is fixed.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| How to make the regression deterministic? | A committed fixture and a fixed list of wrong passphrases | Same ciphertext + same passphrases = same padding outcomes on every run | Re-encrypting per run (that is the flake); a single hand-picked passphrase (proves one garbage shape only) |
