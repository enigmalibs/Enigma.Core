# CODE-REVIEW-A087 — [High] Map wrong passphrase failures — DONE

**Branch:** `review/code-review-a087-wrong-passphrase`
**Plan:** `docs/plan/CODE-REVIEW-A087.md` · finding EXC-01

## Summary

A wrong passphrase on a PBES2 private-key PEM now always raises `CryptographicException`. When the decrypted
garbage happened to carry valid padding, BouncyCastle failed while parsing it and the library reported a malformed
PEM. `PemEnvelope` now treats any failure of the decryption call itself as a failed decryption; the envelope has
already parsed by then, so the PEM is not at fault. RSA, ML-DSA and ML-KEM share that path.

## Files touched

- Modified: `src/Enigma.Core/Internal/PemEnvelope.cs`, `tests/Enigma.Core.UnitTests/PublicKey/RsaKeyTests.cs`,
  `RELEASENOTES.md`
- Created: `tests/Enigma.Core.UnitTests/PublicKey/pk_key_one_iteration.pem`

## Decisions taken at build time

- The *Unreleased* section of `RELEASENOTES.md`, planned for the `net8.0` item, is opened here: this is the first
  consumer-visible change of the run.
- The regression test also asserts that some passphrase reached the garbage-parsing case, so it cannot pass
  vacuously.

## Deviations & follow-ups

- Pre-existing in the baseline: the net8.0 test leg cannot start (runtime not installed). CODE-REVIEW-5BA6 removes it.

## Build/test evidence

- **Run baseline** (Release, run branch before the first dev): build 0 warnings, 0 errors; net10.0 1951 passed,
  0 failed, 0 skipped; net8.0 not runnable (exit 150), so `dotnet test` exits 1.
- After: build 0 warnings; net10.0 1952 passed, 0 failed.
- The new test fails with the previous `PemEnvelope.cs` (`Expected: CryptographicException, Actual: ArgumentException`).
