# FEATURE-AEF4 — Release v3.0.0

**Status:** DONE
**Branch:** `feature/feature-aef4-release-300`
**Plan:** `docs/plan/FEATURE-AEF4.md`

## Summary

Enigma.Core is ready to be published as **3.0.0**. A major version is required: compared with 2.0.0, the package removes
10 public types and 60 public members and adds 5 members to existing interfaces, and a program compiled against 2.0.0
fails to run on it. The release notes are organised for someone who upgrades. No file under `src/` changed except the
project file.

## Files/modules touched

- Modified: `src/Enigma.Core/Enigma.Core.csproj` (`<Version>`, `<PackageReleaseNotes>`), `Directory.Packages.props`,
  `RELEASENOTES.md`, `README.md`, `SECURITY.md`, `docs/RELEASE.md`, `docs/roadmap.md`, `docs/plan/FEATURE-AEF4.md`
- Created: `docs/done/FEATURE-AEF4.md`

## Deviations & follow-ups

- No deviation from the plan. `<Description>` and `<PackageTags>` were checked and needed no change.
- The 2.0.0, 1.1.0 and 1.0.0 sections of `RELEASENOTES.md` are identical to those of the `2.0.0` tag.
- ApiCompat does not report that the `IX509CertificateService` members moved to its new base interfaces. Running an old
  binary showed that this breaks callers too, as CODE-REVIEW-6CC4 had recorded.
- **Follow-up:** `EnablePackageValidation` with a baseline version would answer "did the public API change?" at every
  pack. It is new build infrastructure, so it was not added here.
- Documentation sweep: nothing else is stale. The guides' mentions of 2.0.0 describe the migration from 1.x.
- Tagging and publishing are left to the maintainer.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| State that 2.0.0 data still loads? | Yes, after testing it | Data was exchanged between the two real builds, in both directions | Repeating the review's per-finding statements |
| Mention the GCM warning and the legacy marks? | Yes, one line under *Fixes* | They matter to users, and the *Unreleased* section omitted them | Leaving them to the guides |

## Build/test evidence

- **Baseline** (run branch, `281f24a`): 0 warnings, 2085 of 2085 tests pass.
- `dotnet build Enigma.Core.slnx -c Release --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Core.slnx -c Release`: 2085 passed, 0 failed, 0 skipped. No test added: no behaviour
  changed. The form without `--solution`, which `docs/RELEASE.md` used to give, is refused by the SDK.
- **ApiCompat**, 3.0.0 against 2.0.0: CP0001 × 30, CP0002 × 180, CP0006 × 15 over three target frameworks. Against the
  build before the PolySharp update, only the assembly version differs.
- **Old binary:** a program compiled against 2.0.0 raises `MissingMethodException` or `TypeLoadException` for each of
  the factories, the extension methods and the certificate service. Recompiled unchanged, it runs.
- **Data exchange**, 2.0.0 → 3.0.0 and 3.0.0 → 2.0.0: six cipher configurations, RSA key PEM, signature and OAEP,
  certificate, PKCS#12, ML-DSA and ML-KEM PEM, typed stream records, otpauth URI, and hash, HMAC, CRC and PBKDF2 values.
  All correct. A 1024-bit key made by 2.0.0 imports and signs.
- **.NET 8:** a `net8.0` application restores the package, resolves `lib/netstandard2.0` and builds.
- **Pack-verify:** one file, `Enigma.Core.3.0.0.nupkg`, no `.snupkg`. `README.md` (4412 bytes) and `LICENSE.md` are
  embedded. Title, license, readme and release notes are correct. Dependencies: `BouncyCastle.Cryptography` 2.7.0 on
  both targets, `System.Buffers` 4.6.1 on `netstandard2.0` only, no PolySharp. The verify directory was deleted.
- `dotnet list package`: nothing vulnerable, deprecated or, after this change, outdated.

### Snippet verification

Every C# block was extracted and compiled against the 3.0.0 build. The 47 self-contained samples use only their own
`using` directives and were also run. The 18 fragments got the variables their section establishes. The 19 declaration
listings were compared with the real types by reflection. The 1.x halves of the migration examples (2 blocks and part of
a third) were checked not to compile. A deliberate error was detected, so the check does work.

| File | Snippets | Symbols | Mismatches | Uncertain |
|---|---|---|---|---|
| `block-ciphers.md` | 5 | 17 | 0 | 0 |
| `certificates.md` | 17 | 45 | 0 | 0 |
| `checksum.md` | 5 | 12 | 0 | 0 |
| `encoding.md` | 3 | 9 | 0 | 0 |
| `extensions.md` | 3 | 14 | 0 | 0 |
| `hashing.md` | 4 | 7 | 0 | 0 |
| `hmac.md` | 4 | 9 | 0 | 0 |
| `key-derivation.md` | 2 | 16 | 0 | 0 |
| `otp.md` | 7 | 27 | 0 | 0 |
| `padding.md` | 2 | 12 | 0 | 0 |
| `pqc.md` | 15 | 32 | 0 | 0 |
| `public-key.md` | 11 | 29 | 0 | 0 |
| `stream-ciphers.md` | 4 | 15 | 0 | 0 |
| `utils.md` | 4 | 4 | 0 | 0 |
| `README.md` | 1 | 6 | 0 | 0 |
| **Total** | **87** | **254** | **0** | **0** |
