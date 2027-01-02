# FEATURE-4955 — HKDF key derivation (RFC 5869)

**Status:** IN PROGRESS
**Type:** FEATURE
**Run:** feature/2027-01-02-hkdf-release-310

## Objective

Add HKDF, the HMAC-based extract-and-expand key derivation function of RFC 5869, to `Enigma.Core.KeyDerivation`, in the
shape PBKDF2 and Argon2 already have there, backed by BouncyCastle and proven by tests. Enigma.PasswordManager needs it,
and it is the one primitive its security design found missing.

## Context & constraints

- **The consumer.** `docs/security-design.html` of Enigma.PasswordManager uses HKDF-SHA-256 twice: to turn the Argon2id
  output, followed by the key file's secret, into the key-encryption key (label `enigma-pm/v1/kek`); and to derive one
  sub-key per purpose from the random vault key. Its decision 7 is "HKDF added to Enigma.Core before the applications".
- **The module.** `IPbkdf2Service` and `IArgon2Service` have one `DeriveKey` that takes `byte[]` and a module enum with a
  default (`Pbkdf2Prf`, `Argon2Variant`); their factories have one parameterless method. The services are stateless,
  `public sealed`, and leave the caller's arrays alone. HKDF follows all of it.
- **BouncyCastle 2.7.0**, decompiled while planning: `HkdfBytesGenerator(IDigest)` with `HkdfParameters(ikm, salt, info)`
  derives in full, and `HkdfParameters.SkipExtractParameters(prk, info)` expands only. Its extract step is private. A
  `null` or empty salt becomes a key of HashLen zero bytes, a `null` info becomes empty, and asking for more than
  255 × HashLen bytes throws BouncyCastle's `DataLengthException`.
- No `Org.BouncyCastle.*` type on the public surface; both isolation guards stay green.
- `netstandard2.0` and `net10.0`: `byte[]` only, no `Span`. Zero-warning build. XML docs on every public member.
- No new package. The tests run on `net10.0`, where `System.Security.Cryptography.HKDF` exists and can serve as an
  independent reference.

## Public surface

All in `Enigma.Core.KeyDerivation`. Nothing existing changes.

```csharp
public enum HkdfHash { Sha256, Sha384, Sha512, Sha1 }

public interface IHkdfService
{
    byte[] DeriveKey(byte[] inputKeyMaterial, byte[]? salt, byte[]? info, int keySizeBytes, HkdfHash hash = HkdfHash.Sha256);
    byte[] Extract(byte[] inputKeyMaterial, byte[]? salt, HkdfHash hash = HkdfHash.Sha256);
    byte[] Expand(byte[] pseudorandomKey, byte[]? info, int keySizeBytes, HkdfHash hash = HkdfHash.Sha256);
}

public interface IHkdfServiceFactory { IHkdfService CreateHkdfService(); }

public sealed class HkdfService : IHkdfService { }
public sealed class HkdfServiceFactory : IHkdfServiceFactory { }
```

| Input | Rule |
|---|---|
| `inputKeyMaterial` | Not `null`. Empty is accepted, as in the RFC |
| `salt` | `null` or empty means HashLen zero bytes (RFC 5869 §2.2) |
| `info` | `null` means empty |
| `keySizeBytes` | From 1 to 255 × HashLen: 8160 for SHA-256, 12240 for SHA-384, 16320 for SHA-512, 5100 for SHA-1 |
| `pseudorandomKey` | Not `null`, and at least HashLen bytes (RFC 5869 §2.3) |
| `hash` | A defined value |

| Failure | Exception, naming the parameter |
|---|---|
| `inputKeyMaterial` or `pseudorandomKey` is `null` | `ArgumentNullException` |
| `keySizeBytes` out of range | `ArgumentOutOfRangeException` |
| `pseudorandomKey` shorter than HashLen | `ArgumentException` |
| `hash` undefined | `ArgumentOutOfRangeException` |

## PHASE01 — HKDF service, factory and tests

**Status:** DONE

### Steps

1. `HkdfHash.cs`: the enum, SHA-256 first so that it is also the zero value, SHA-1 last and marked as legacy.
2. `IHkdfService.cs`, `IHkdfServiceFactory.cs`: the interfaces, with the rules above in their XML docs.
3. `HkdfService.cs`: validate first, then `DeriveKey` and `Expand` through `HkdfBytesGenerator`, and `Extract` as
   HMAC-Hash(salt, IKM) through BouncyCastle's `HMac`. A private switch maps `HkdfHash` to the digest.
4. `HkdfServiceFactory.cs`: returns a new `HkdfService`.
5. Tests in `tests/Enigma.Core.UnitTests/KeyDerivation/`:
   - `hkdf.csv`: the seven vectors of RFC 5869 appendix A, plus SHA-384 and SHA-512 vectors computed with an independent
     implementation and marked as such;
   - `HkdfServiceTests.cs`: the vectors through `Extract`, `DeriveKey` and `Expand`; the `null` and empty rules;
     composition; inputs left unchanged; parallel calls; the factory;
   - `HkdfReferenceTests.cs`: agreement with .NET's `HKDF` for the four hashes over a range of lengths;
   - `HkdfArgumentTests.cs`: the exception table;
   - `KeyDerivationBouncyCastleIsolationTests.cs`: the HKDF types join the sanity assertions.

### Acceptance criteria

- The public surface gains exactly the five types above, documented; no existing type or member changes.
- For the seven RFC 5869 vectors, `Extract` returns the PRK, and `DeriveKey` and `Expand` return the OKM.
- SHA-384 and SHA-512 are pinned by vectors. The four hashes agree with .NET's `HKDF` for lengths that include 1,
  HashLen − 1, HashLen, HashLen + 1 and 255 × HashLen.
- `DeriveKey` equals `Expand` of `Extract` for every hash. A `null` salt, an empty salt and HashLen zero bytes give the
  same key; a `null` info and an empty info give the same key.
- Every row of the exception table is tested with its parameter name, and 255 × HashLen + 1 bytes is refused for each
  hash. No BouncyCastle exception type reaches the caller.
- The input arrays are unchanged after a call, and one instance gives the same results from parallel calls.
- Both isolation guards pass.
- The Release build has no warning on either target framework, and the whole suite passes.

## PHASE02 — HKDF guide and documentation

**Status:** TODO

### Steps

1. `docs/guides/key-derivation.md`: the introduction names both kinds of derivation; HKDF joins the function table, with
   a `HkdfHash` table (output size, longest key); the inputs are described; three samples (a key from a shared secret;
   one extraction, several keys; a password through Argon2id, then HKDF sub-keys); notes on what HKDF is not for, on
   labels, on the salt, on the length limit and on buffer lifetime.
2. `docs/guides/README.md`, `README.md` (*Features*) and `CLAUDE.md` (*Project layout*): name HKDF.
3. Compile and run every snippet of the guide against the built library, in a scratch project that is not committed.

### Acceptance criteria

- The guide covers the three operations, the four hashes and every rule of the tables above, and says that HKDF does
  not replace Argon2 or PBKDF2 for a password.
- Every snippet of `docs/guides/key-derivation.md` compiles and runs against the built library. The completion record
  has the coverage table: snippets, symbols, mismatches, uncertain.
- The two indexes and `CLAUDE.md` name HKDF. The packed `README.md` gains no relative link.
- No C# file changes. The build has no warning and the whole suite passes.

## Out of scope

- The release: `FEATURE-23C5`.
- The other gaps the security design lists (one-call authenticated encryption of a `byte[]`, constant-time comparison,
  wiping, an unbiased random integer, a secret input for Argon2): that design takes them from .NET or the application.
- HKDF over SHA-3, HKDF-Expand-Label of TLS 1.3, `Span` overloads, and a hash fixed at creation through an enum-keyed
  factory. Each can be added later without breaking this surface.
- Changing PBKDF2 or Argon2.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which operations? | `DeriveKey`, `Extract` and `Expand` | RFC 5869 defines two steps, and deriving several keys from one secret is an extraction followed by several expansions; .NET, Go and Python expose the three | `DeriveKey` alone: expand-only use would need a second release |
| Where is the hash chosen? | Per call, with a default, from a parameterless `CreateHkdfService()` | What PBKDF2 and Argon2 do in the same module; CODE-REVIEW-65C6 left the key-derivation factories out of the enum-keyed `Create` | `Create(HkdfHash)` with named extensions: a second convention inside one module |
| Which hashes? | SHA-256 (default), SHA-384, SHA-512, SHA-1 | The set of `Pbkdf2Prf`; SHA-1 is what four of the seven RFC vectors use and what older protocols need, and HMAC-SHA-1 is not broken as a PRF | SHA-2 only: no interoperability and fewer official vectors; SHA-3: nothing asks for it |
| A new enum, or an existing one? | A new `HkdfHash` | Each module has its own (`Pbkdf2Prf`, `RsaOaepHash`, `OtpHashAlgorithm`); `HmacAlgorithm` has no SHA-384 and belongs to another namespace | Reusing `HmacAlgorithm` or `Pbkdf2Prf` |
| Order of the enum values? | SHA-256 first, SHA-1 last | The zero value is then the recommended one; the newer enums put the legacy values last | The order of `Pbkdf2Prf`, whose zero value is SHA-1 |
| Which implementation? | BouncyCastle's `HkdfBytesGenerator`; `Extract` over its `HMac` | The draft names BouncyCastle, which backs every implementation here; its extract step is private, and is one HMAC | A loop of our own over `IHmacService`: cryptographic code to maintain for no gain |
| Are `salt` and `info` optional parameters? | Required, and they accept `null` | Each call then states its salt and its label, so leaving the label out is visible; the order is the siblings': secret, salt, parameters, size, enum | `= null` defaults, as .NET has: a missing label goes unnoticed |
| Which exception for a bad `keySizeBytes`? | `ArgumentOutOfRangeException` for both bounds | One type for one parameter, with the value; it derives from the `ArgumentException` the siblings throw, so existing handlers catch it | `ArgumentException` below and another type above |
| A pseudorandom key shorter than HashLen? | Refused | RFC 5869 §2.3 requires HashLen bytes; .NET refuses it too | Passing it to HMAC, which accepts any length |
| An empty input key material? | Accepted; `null` is refused | The RFC allows it, and protocols such as Noise extract with an empty input and a secret salt | Refusing it, which breaks those protocols |
| Clearing keys and intermediate values? | No, and the documentation says so | The module's rule: the caller owns its arrays; BouncyCastle copies its inputs internally, out of reach | Clearing only what is reachable, which would promise more than it delivers |
| Asynchronous or stream overloads? | No | The inputs are keys of a few bytes; PBKDF2 and Argon2 have none | `DeriveKeyAsync` |
| What are the tests checked against? | RFC 5869 appendix A, pinned SHA-384/512 vectors, and .NET's `HKDF` | The RFC has no SHA-384 or SHA-512 vector; .NET's implementation shares no code with BouncyCastle | RFC vectors alone: two hashes untested |
| One phase or two? | Two: code with its tests, then documentation | Each is one reviewable commit | One commit of code, tests and four documents |
