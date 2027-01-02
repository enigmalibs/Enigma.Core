# FEATURE-4955-PHASE01 — HKDF service, factory and tests

**Status:** DONE
**Run:** feature/2027-01-02-hkdf-release-310
**Plan:** `docs/plan/FEATURE-4955.md`

## Summary

`Enigma.Core.KeyDerivation` has HKDF (RFC 5869): `IHkdfService` with `DeriveKey`, `Extract` and `Expand`, created by
`HkdfServiceFactory.CreateHkdfService()`, with the hash chosen per call through `HkdfHash` (SHA-256 by default, SHA-384,
SHA-512, and SHA-1 for interoperability). BouncyCastle does the work and stays off the public surface. Nothing existing
changed: the five types are new files.

## Files/modules touched

- Created: `src/Enigma.Core/KeyDerivation/HkdfHash.cs`, `IHkdfService.cs`, `IHkdfServiceFactory.cs`, `HkdfService.cs`,
  `HkdfServiceFactory.cs`
- Created: `tests/Enigma.Core.UnitTests/KeyDerivation/hkdf.csv`, `HkdfServiceTests.cs`, `HkdfReferenceTests.cs`,
  `HkdfArgumentTests.cs`, `HkdfTestData.cs`
- Modified: `tests/Enigma.Core.UnitTests/KeyDerivation/KeyDerivationBouncyCastleIsolationTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-4955.md`; created `docs/done/FEATURE-4955-PHASE01.md`

## Deviations & follow-ups

- One file more than planned: `HkdfTestData.cs` holds what the three test classes share (the service, the hashes as
  theory data, the output size of each hash).
- **Not cleared, by design:** BouncyCastle copies the input key material, the salt and the label inside
  `HkdfParameters`, and keeps the pseudorandom key inside its HMAC. The service cannot reach those copies, so it clears
  nothing and says so in its documentation. A caller can clear its own arrays and the keys it receives.
- Documentation sweep: `README.md`, `CLAUDE.md`, `docs/guides/key-derivation.md` and `docs/guides/README.md` list
  PBKDF2 and Argon2 only. They are PHASE02's subject and were left for it. Nothing else is stale.
- No pre-existing warning or failing test. No line-ending change to report.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Where do the SHA-384 and SHA-512 vectors come from? | The inputs of RFC 5869 A.1 to A.3, computed with Python's `hmac` module | The RFC has none; that implementation shares nothing with BouncyCastle or .NET, and reproduces the seven published cases | Wycheproof's files, which could not be fetched in this run |
| How does the vector file name its source? | A first column, `vector`, that the tests ignore | `CsvData` has no comment syntax, and a reader of the file must tell a published case from a computed one | A comment line, which the loader would parse as a row |
| Which lengths against .NET? | 1, HashLen − 1, HashLen, HashLen + 1, 2 × HashLen, 2 × HashLen + 1, the limit − 1, the limit | An off-by-one in the block loop shows at a block boundary and at the 255th block | Random lengths, which may miss both |
| Is "a new instance per call" pinned for the factory? | No, only the type returned | The service is stateless, so sharing one instance later must stay possible | The assertion the checksum factory tests make |
| An empty salt in `Extract`? | Replaced by HashLen zero bytes before it reaches the HMAC | The same key by the definition of HMAC, and the same thing `HkdfParameters` does for `DeriveKey` | Passing a zero-length key to BouncyCastle |

## Build/test evidence

- **Baseline of the run** (run branch, `a54d436`, before this dev): `dotnet build Enigma.Core.slnx -c Release
  --no-incremental` gave 0 warnings and 0 errors; `dotnet test --solution Enigma.Core.slnx -c Release` gave 2085 of
  2085 passed.
- After this dev, same commands: 0 warnings, 0 errors on `netstandard2.0` and `net10.0`; **2283 of 2283 passed**, 0
  skipped. Green at the first run: no fix cycle.
- 198 tests added: `HkdfServiceTests` 75, `HkdfReferenceTests` 68, `HkdfArgumentTests` 55. The isolation guard of the
  module now asserts the five HKDF types, and the assembly-wide one passes.

| Acceptance criterion | Evidence |
|---|---|
| Five new public types, documented; nothing existing changes | `git status`: five new files under `src/`, none modified; 17 HKDF entries in `Enigma.Core.xml` for each target framework; the build fails on a missing XML comment |
| The seven RFC 5869 vectors | `Extract_`, `DeriveKey_` and `Expand_KnownVector_…`: 13 rows each, the first seven from the RFC |
| SHA-384 and SHA-512 pinned; four hashes agree with .NET | Rows 8 to 13 of `hkdf.csv`; `HkdfReferenceTests` over five shapes of input and eight lengths per hash |
| Composition; absent salt and label | `DeriveKey_EqualsExpandOfExtract`, `…_AbsentSalt_IsASaltOfZeroBytes`, `NullInfo_IsAnEmptyInfo` |
| The exception table, 255 × HashLen + 1 refused | `HkdfArgumentTests`; `Assert.Throws` matches the exact type, so a BouncyCastle exception would fail them |
| Inputs unchanged; parallel calls | `Calls_DoNotModifyTheirInputs`, `DeriveKey_ParallelCallsOnOneInstance_GiveTheSameKeys` (256 calls) |
| Isolation guards | `KeyDerivationBouncyCastleIsolationTests`, `BouncyCastleIsolationTests` |

- The seven published vectors were typed from the RFC and then recomputed from their inputs with the independent
  implementation: each pseudorandom key and each output matched, byte for byte.
- BouncyCastle 2.7.0's `HkdfBytesGenerator` and `HkdfParameters` were decompiled before writing the service: the
  treatment of an absent salt and label, and the exception past 255 blocks, are as the plan states.
