# CODE-REVIEW-C16C — [Medium] Merge copy-pasted variants — DONE

**Branch:** `review/code-review-c16c-merge-variants`
**Plan:** `docs/plan/CODE-REVIEW-C16C.md` · finding SOLID-01

## Summary

Every pair named by the finding now has one implementation: `CrcEngine` for the two CRC services, `MLKeyPemCodec` for
the two PQC PEM services, `PaddingMapper` for the two `PaddingScheme` mappings, and `RsaKey.BcPublicKey` instead of
`DerivePublicKey`. The cipher loops were merged by CODE-REVIEW-D302. Behaviour and public surface are unchanged.

## Files touched

- Created: `src/Enigma.Core/Checksum/CrcEngine.cs`, `src/Enigma.Core/Padding/PaddingMapper.cs`,
  `src/Enigma.Core/Asymmetric/Pqc/MLKeyPemCodec.cs`
- Modified: `src/Enigma.Core/Checksum/{Crc16Service,Crc32Service}.cs`,
  `src/Enigma.Core/Asymmetric/Pqc/{MLDsaPemService,MLKemPemService}.cs`, `src/Enigma.Core/Padding/PaddingService.cs`,
  `src/Enigma.Core/Symmetric/BlockCiphers/BlockCipherService.cs`,
  `src/Enigma.Core/Certificates/{X509CertUtils,X509CertificateService}.cs`
- Deleted: `src/Enigma.Core/Symmetric/BlockCiphers/{BlockCipherPaddingFactory,IBlockCipherPaddingFactory}.cs`

## Decisions taken at build time

- `MLKeyPemCodec` is an internal abstract class with one private nested subclass per family, not a class configured
  with delegates: nine delegates would have been harder to read. Nothing of it reaches the public surface.

## Deviations & follow-ups

- The parameter-set mappings in `MLParameterSets` stay per family: they map different enums to different types.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2036 passed, 0 failed; no test file changed.
- The exported API (656 types and members) is identical to that of the previous build, and so is the output of the
  11 496 cipher cases described in `docs/done/CODE-REVIEW-D302.md`.
