# CODE-REVIEW-65C6 — [Low] Key factories by algorithm enum — DONE

**Branch:** `review/code-review-65c6-enum-keyed-factories`
**Plan:** `docs/plan/CODE-REVIEW-65C6.md` · finding SOLID-06

## Summary

The hash, HMAC, block-cipher, stream-cipher and checksum factories have one member, `Create(<algorithm enum>, …)`, so
a new algorithm no longer adds a member to a public interface. The named methods are extension members over it, with
their documentation unchanged.

## Files touched

- Created: `src/Enigma.Core/Symmetric/BlockCiphers/{BlockCipherAlgorithm,BlockCipherServiceFactoryExtensions}.cs`,
  `src/Enigma.Core/Symmetric/StreamCiphers/{StreamCipherAlgorithm,StreamCipherServiceFactoryExtensions}.cs`,
  `src/Enigma.Core/Hashing/Hash/{DigestAlgorithm,HashServiceFactoryExtensions}.cs`,
  `src/Enigma.Core/Hashing/Hmac/{HmacAlgorithm,HmacServiceFactoryExtensions}.cs`,
  `src/Enigma.Core/Checksum/{ChecksumAlgorithm,ChecksumServiceFactoryExtensions}.cs`,
  `tests/Enigma.Core.UnitTests/Api/EnumKeyedFactoryTests.cs`
- Modified: the five factory interfaces and their implementations in the same folders,
  `tests/Enigma.Core.UnitTests/BlockCiphers/SymmetricBlockCipherBouncyCastleIsolationTests.cs`, `CLAUDE.md`,
  `docs/guides/{block-ciphers,stream-ciphers,hashing,hmac,checksum}.md`, `RELEASENOTES.md`
- Deleted: `src/Enigma.Core/Symmetric/BlockCiphers/BlockCipherEngineFactory.cs`

## Decisions taken at build time

- `BlockCipherEngineFactory` became the switch inside its only caller.
- In `DigestAlgorithm` and `HmacAlgorithm`, SHA-256 comes first and the weak algorithms last, so an uninitialized value
  does not select a broken one.
- SHA-3 has one enum value per output size, named as in .NET (`Sha3_256`). `CreateSha3Service(bitLength)` maps to them
  and still throws `ArgumentException` for any other size.
- The named methods do not check for a null factory: the call to `Create` throws the same `NullReferenceException` as
  the interface call did.

## Deviations & follow-ups

- A caller that never imports the factory's namespace (it only holds the factory in a `var`, for example) must add the
  `using`. The release notes say so.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2081 passed, 0 failed (5 new tests), and the same against the `netstandard2.0` build. No existing
  call site changed.
- Exported API compared before and after: only the moved methods, the five `Create` members and the five enums differ.
- 11,496 cipher cases give the same output, progress and exceptions as the build from before the review fixes.
