# Enigma.Core — Roadmap

Single registry of all tracked work items. Details live in `docs/plan/<ID>.md`; completion
records in `docs/done/<ID>.md`. Row order is the work order (append new items last).

| ID               | Title                                                                         | Status      | Plan                          |
|------------------|-------------------------------------------------------------------------------|-------------|-------------------------------|
| FEATURE-56AA     | Repository & solution bootstrap                                               | DONE        | docs/plan/FEATURE-56AA.md     |
| FEATURE-4442     | Abstraction skeleton (interfaces + empty impls)                               | DONE        | docs/plan/FEATURE-4442.md     |
| - PHASE01        | Shared foundation (root types + shared enums)                                 | DONE        | (in FEATURE-4442.md)          |
| - PHASE02        | Symmetric (BlockCiphers, StreamCiphers) + Padding                             | DONE        | (in FEATURE-4442.md)          |
| - PHASE03        | Hashing (Hash, Hmac) + KeyDerivation                                          | DONE        | (in FEATURE-4442.md)          |
| - PHASE04        | Otp + Encoding                                                                | DONE        | (in FEATURE-4442.md)          |
| - PHASE05        | Asymmetric (PublicKey, Pqc)                                                   | DONE        | (in FEATURE-4442.md)          |
| - PHASE06        | Certificates (X.509)                                                          | DONE        | (in FEATURE-4442.md)          |
| FEATURE-61D1     | Implementation foundation (packages, test harness, shared Extensions/Utils)   | DONE        | docs/plan/FEATURE-61D1.md     |
| FEATURE-0399     | Encoding implementation (Base64, Hex, Base32)                                 | DONE        | docs/plan/FEATURE-0399.md     |
| FEATURE-26A5     | Hashing implementation (Hash + HMAC)                                          | DONE        | docs/plan/FEATURE-26A5.md     |
| FEATURE-679F     | KeyDerivation implementation (PBKDF2 + Argon2)                                | DONE        | docs/plan/FEATURE-679F.md     |
| FEATURE-5761     | OTP implementation (HOTP, TOTP, provisioning)                                 | DONE        | docs/plan/FEATURE-5761.md     |
| - PHASE01        | HOTP/TOTP services + factories (full RFC parity)                              | DONE        | (in FEATURE-5761.md)          |
| - PHASE02        | Provisioning (un-defer OtpProvisioning + OtpAuthParameters as DI service)     | DONE        | (in FEATURE-5761.md)          |
| FEATURE-534F     | Symmetric implementation (Block + Stream ciphers) + Padding                   | DONE        | docs/plan/FEATURE-534F.md     |
| - PHASE01        | Padding                                                                       | DONE        | (in FEATURE-534F.md)          |
| - PHASE02        | BlockCiphers (12 algorithms, 4 modes incl. GCM + AAD)                         | DONE        | (in FEATURE-534F.md)          |
| - PHASE03        | StreamCiphers                                                                 | DONE        | (in FEATURE-534F.md)          |
| FEATURE-2E3E     | Asymmetric.PublicKey implementation (RSA)                                     | DONE        | docs/plan/FEATURE-2E3E.md     |
| FEATURE-0D6D     | Asymmetric.Pqc implementation (ML-DSA, ML-KEM)                                | DONE        | docs/plan/FEATURE-0D6D.md     |
| FEATURE-099B     | Certificates implementation (X.509)                                           | DONE        | docs/plan/FEATURE-099B.md     |
| - PHASE01        | Generation, CSR & issuance (+ restored extension controls & CSR verification) | DONE        | (in FEATURE-099B.md)          |
| - PHASE02        | Chain validation & CRL revocation                                             | DONE        | (in FEATURE-099B.md)          |
| - PHASE03        | CertificateInfo parsing, PFX & DER (restored)                                 | DONE        | (in FEATURE-099B.md)          |
| FEATURE-4620     | NuGet release preparation (v1.0.0)                                            | DONE        | docs/plan/FEATURE-4620.md     |
| - PHASE01        | Package metadata & build config + license check                               | DONE        | (in FEATURE-4620.md)          |
| - PHASE02        | Per-category documentation & samples                                          | DONE        | (in FEATURE-4620.md)          |
| - PHASE03        | Summary README + release notes + community files                              | DONE        | (in FEATURE-4620.md)          |
| - PHASE04        | Release runbook & final cut prep                                              | DONE        | (in FEATURE-4620.md)          |
| FEATURE-28C7     | Release-doc polish: drop Downloads badge & verify guide/README samples        | DONE        | docs/plan/FEATURE-28C7.md     |
| FEATURE-797D     | BouncyCastle 2.7.0 upgrade & v1.1.0 release                                   | DONE        | docs/plan/FEATURE-797D.md     |
| - PHASE01        | Upgrade to BouncyCastle 2.7.0                                                 | DONE        | (in FEATURE-797D.md)          |
| - PHASE02        | Release v1.1.0                                                                | DONE        | (in FEATURE-797D.md)          |
| FEATURE-5413     | PQC PEM services (ML-DSA / ML-KEM)                                            | DONE        | docs/plan/FEATURE-5413.md     |
| - PHASE01        | Shared PEM internals + ML-DSA PEM service                                     | DONE        | (in FEATURE-5413.md)          |
| - PHASE02        | ML-KEM PEM service                                                            | DONE        | (in FEATURE-5413.md)          |
| FEATURE-6852     | RsaKey handle for the PublicKey module (BREAKING)                             | DONE        | docs/plan/FEATURE-6852.md     |
| - PHASE01        | RsaKey + PBES2 write / three-format read (additive)                           | DONE        | (in FEATURE-6852.md)          |
| - PHASE02        | Cut the PEM-string surface (BREAKING)                                         | DONE        | (in FEATURE-6852.md)          |
| FEATURE-57A9     | Certificates on the RsaKey handle (BREAKING)                                  | DONE        | docs/plan/FEATURE-57A9.md     |
| FEATURE-D254     | Checksum module (CRC-16 & CRC-32)                                             | DONE        | docs/plan/FEATURE-D254.md     |
| FEATURE-19C7     | Release v2.0.0                                                                | DONE        | docs/plan/FEATURE-19C7.md     |
| CODE-REVIEW-A087 | [High] Map wrong passphrase failures                                          | DONE        | docs/plan/CODE-REVIEW-A087.md |
| CODE-REVIEW-A1F7 | [High] Reject stale or foreign CRLs                                           | DONE        | docs/plan/CODE-REVIEW-A1F7.md |
| CODE-REVIEW-5BA6 | [Medium] Drop the end-of-life net8.0                                          | DONE        | docs/plan/CODE-REVIEW-5BA6.md |
| CODE-REVIEW-A3BD | [Medium] Move tests to xunit.v3 4.x                                           | DONE        | docs/plan/CODE-REVIEW-A3BD.md |
| CODE-REVIEW-4785 | [Medium] Contain BouncyCastle exceptions                                      | DONE        | docs/plan/CODE-REVIEW-4785.md |
| CODE-REVIEW-35C5 | [Medium] Guard stream extension inputs                                        | DONE        | docs/plan/CODE-REVIEW-35C5.md |
| CODE-REVIEW-3701 | [Medium] Validate otpauth URIs on parse                                       | DONE        | docs/plan/CODE-REVIEW-3701.md |
| CODE-REVIEW-549A | [Medium] Check issuance inputs agree                                          | DONE        | docs/plan/CODE-REVIEW-549A.md |
| CODE-REVIEW-D302 | [Medium] Make cipher I/O truly async                                          | DONE        | docs/plan/CODE-REVIEW-D302.md |
| CODE-REVIEW-BE02 | [Medium] Warn on unverified GCM output                                        | DONE        | docs/plan/CODE-REVIEW-BE02.md |
| CODE-REVIEW-D5A5 | [Medium] Pin the PKCS#12 protection                                           | DONE        | docs/plan/CODE-REVIEW-D5A5.md |
| CODE-REVIEW-5564 | [Medium] Floor RSA size, flag weak algos                                      | DONE        | docs/plan/CODE-REVIEW-5564.md |
| CODE-REVIEW-C16C | [Medium] Merge copy-pasted variants                                           | DONE        | docs/plan/CODE-REVIEW-C16C.md |
| CODE-REVIEW-6CC4 | [Medium] Split the certificate interface                                      | DONE        | docs/plan/CODE-REVIEW-6CC4.md |
| CODE-REVIEW-4F88 | [Medium] Test the untested failure modes                                      | DONE        | docs/plan/CODE-REVIEW-4F88.md |
| CODE-REVIEW-800E | [Low] Fix argument exception details                                          | DONE        | docs/plan/CODE-REVIEW-800E.md |
| CODE-REVIEW-9A0A | [Low] Copy data in NoPaddingService                                           | DONE        | docs/plan/CODE-REVIEW-9A0A.md |
| CODE-REVIEW-9D04 | [Low] Drop unused internal interfaces                                         | DONE        | docs/plan/CODE-REVIEW-9D04.md |
| CODE-REVIEW-34D2 | [Low] Inject the clock, share the RNG                                         | DONE        | docs/plan/CODE-REVIEW-34D2.md |
| CODE-REVIEW-0687 | [Low] Cut stream helper allocations                                           | DONE        | docs/plan/CODE-REVIEW-0687.md |
| CODE-REVIEW-65C6 | [Low] Key factories by algorithm enum                                         | DONE        | docs/plan/CODE-REVIEW-65C6.md |
| CODE-REVIEW-320F | [Low] Share the BouncyCastle guard walk                                       | DONE        | docs/plan/CODE-REVIEW-320F.md |
| CODE-REVIEW-1230 | [Low] Name extensions by receiver type                                        | DONE        | docs/plan/CODE-REVIEW-1230.md |
| CODE-REVIEW-668F | [Low] Remove unexplained null-forgiving                                       | DONE        | docs/plan/CODE-REVIEW-668F.md |
| CODE-REVIEW-7BE3 | [Low] Clean up stale leftovers                                                | DONE        | docs/plan/CODE-REVIEW-7BE3.md |
| FEATURE-AEF4     | Release v3.0.0                                                                | DONE        | docs/plan/FEATURE-AEF4.md     |
| FEATURE-3793     | Release v3.0.1 with a package icon                                            | DONE        | docs/plan/FEATURE-3793.md     |
| FEATURE-3135     | NuGet packaging scripts                                                       | DONE        | docs/plan/FEATURE-3135.md     |
| FEATURE-4955     | HKDF key derivation (RFC 5869)                                                | IN PROGRESS | docs/plan/FEATURE-4955.md     |
| - PHASE01        | HKDF service, factory and tests                                               | DONE        | (in FEATURE-4955.md)          |
| - PHASE02        | HKDF guide and documentation                                                  | TODO        | (in FEATURE-4955.md)          |
| FEATURE-23C5     | Release v3.1.0                                                                | TODO        | docs/plan/FEATURE-23C5.md     |
