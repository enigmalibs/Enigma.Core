# Key Derivation

Enigma.Core derives cryptographic key material through a small service/factory pattern, from two kinds of input:

- **A password**, which is easy to guess. Create an `IPbkdf2Service` from `Pbkdf2ServiceFactory` or an `IArgon2Service` from `Argon2ServiceFactory`, then call `DeriveKey` with the password, salt, cost parameters and desired key length per call. Their cost is what makes each guess expensive.
- **A secret that is already strong**: the shared secret of a key exchange, a random master key, or the output of one of the two functions above. Create an `IHkdfService` from `HkdfServiceFactory` and call `DeriveKey` with the secret, an optional salt, a label and the desired key length. HKDF is fast by design, so it adds no protection to a password.

All three functions are BouncyCastle-backed. Each derivation is deterministic: the same inputs always produce the same key, which is what lets you re-derive a key for verification or decryption.

## Supported functions

| Function | Factory | Service | Namespace |
| --- | --- | --- | --- |
| PBKDF2 | `Pbkdf2ServiceFactory` | `IPbkdf2Service` | `Enigma.Core.KeyDerivation` |
| Argon2 | `Argon2ServiceFactory` | `IArgon2Service` | `Enigma.Core.KeyDerivation` |
| HKDF | `HkdfServiceFactory` | `IHkdfService` | `Enigma.Core.KeyDerivation` |

- **PBKDF2** (Password-Based Key Derivation Function 2) iterates an HMAC over the password and salt; the iteration count is the tunable work factor. The backing pseudorandom function is chosen per call via `Pbkdf2Prf`:

  | `Pbkdf2Prf` | HMAC hash |
  | --- | --- |
  | `Pbkdf2Prf.HmacSha1` | SHA-1 (legacy interop; prefer a stronger PRF) |
  | `Pbkdf2Prf.HmacSha256` | SHA-256 (default) |
  | `Pbkdf2Prf.HmacSha384` | SHA-384 |
  | `Pbkdf2Prf.HmacSha512` | SHA-512 |

- **Argon2** is a memory-hard function whose tunable memory, time and parallelism costs make brute-force attacks expensive on both CPUs and GPUs. The variant and version are chosen per call:

  | `Argon2Variant` | Memory access | Notes |
  | --- | --- | --- |
  | `Argon2Variant.Argon2d` | data-dependent | maximizes GPU-cracking resistance; susceptible to side-channel timing attacks |
  | `Argon2Variant.Argon2i` | data-independent | resists side-channel timing attacks |
  | `Argon2Variant.Argon2id` | hybrid | recommended default; combines both strengths |

  | `Argon2Version` | Meaning |
  | --- | --- |
  | `Argon2Version.Version10` | version 1.0 (0x10); compatibility with older tools |
  | `Argon2Version.Version13` | version 1.3 (0x13); current spec and recommended default |

- **HKDF** (HMAC-based Extract-and-Expand Key Derivation Function, RFC 5869) works in two steps. *Extract* condenses the input key material, with an optional salt, into a pseudorandom key as long as the output of the hash. *Expand* stretches that key into the number of bytes you ask for, bound to an optional label. `IHkdfService` has one method per use:

  | Method | Does | Use it to |
  | --- | --- | --- |
  | `DeriveKey` | extract, then expand | derive a key from a secret in one call |
  | `Extract` | the first step | get the pseudorandom key, to expand several times |
  | `Expand` | the second step | derive one key per label from a pseudorandom key |

  The hash behind the HMAC is chosen per call via `HkdfHash`. It sets the size of the pseudorandom key and the longest key that can be derived, 255 times that size:

  | `HkdfHash` | Pseudorandom key | Longest derived key | Notes |
  | --- | --- | --- | --- |
  | `HkdfHash.Sha256` | 32 bytes | 8160 bytes | default |
  | `HkdfHash.Sha384` | 48 bytes | 12240 bytes | |
  | `HkdfHash.Sha512` | 64 bytes | 16320 bytes | |
  | `HkdfHash.Sha1` | 20 bytes | 5100 bytes | interoperability with existing protocols; prefer SHA-256 for new designs |

## Key types

Passwords, salts and the derived keys are all plain `byte[]` supplied by and returned to the caller — the service holds no key state.

- **Password** — the raw bytes to derive from. Encode a text password to UTF-8 with the `GetUtf8Bytes()` extension from `Enigma.Core.Extensions`, or with `System.Text.Encoding.UTF8.GetBytes(...)`. The array is used as-is: it is neither re-encoded nor cleared, so the caller owns its encoding and lifetime.
- **Salt** — should be random and unique per password. Generate it with `Enigma.Core.Utils.RandomUtils.GenerateRandomBytes(int size)`; 16 bytes is a common choice. The salt need not be secret — store or transmit it alongside the derived key's ciphertext so the key can be re-derived.
- **Derived key** — the return value, exactly `keySizeBytes` bytes long. Size it to the consumer, for example 32 bytes for an AES-256 key.

HKDF takes other inputs:

- **Input key material** — the secret to derive from. It must already be hard to guess; it need not be uniformly random, which is what extraction is for.
- **Salt** — optional, and not secret. A random salt makes the derivation independent of any other use of the same secret. Pass `null` when there is none: HKDF then uses as many zero bytes as the hash outputs, and an empty array means the same.
- **Info** — optional: a label that names what the key is for, such as `"my-app/v1/encryption"` encoded to bytes. Two labels give two unrelated keys from the same secret. `null` is the same as an empty label.
- **Pseudorandom key** — what `Extract` returns and `Expand` takes. It is a secret, and not a key to encrypt with. `Expand` refuses one shorter than the output of the hash.

## Usage

Construct the factory directly with `new` — the factory is a plain class, there is no DI-container helper. (The `IPbkdf2ServiceFactory` / `IPbkdf2Service`, `IArgon2ServiceFactory` / `IArgon2Service` and `IHkdfServiceFactory` / `IHkdfService` interfaces are DI-registration-friendly if you want to register them in your own container.)

### PBKDF2

Derive a 32-byte key from a UTF-8 password and a random 16-byte salt, using 600,000 iterations of PBKDF2-HMAC-SHA256.

```csharp
using Enigma.Core.Extensions;
using Enigma.Core.KeyDerivation;
using Enigma.Core.Utils;

var factory = new Pbkdf2ServiceFactory();
IPbkdf2Service pbkdf2 = factory.CreatePbkdf2Service();

byte[] password = "correct horse".GetUtf8Bytes();
byte[] salt = RandomUtils.GenerateRandomBytes(16); // random, unique per password

byte[] key = pbkdf2.DeriveKey(
    password,
    salt,
    iterations: 600_000,   // OWASP (2023) floor for PBKDF2-HMAC-SHA256
    keySizeBytes: 32,      // 256-bit key
    prf: Pbkdf2Prf.HmacSha256);

// key is 32 bytes. Store `salt` alongside the ciphertext so `key` can be re-derived later.
```

### Argon2

Derive a 32-byte key with Argon2id using RFC 9106's second recommended option: time cost 3, 64 MiB of memory and 4 lanes.

```csharp
using Enigma.Core.Extensions;
using Enigma.Core.KeyDerivation;
using Enigma.Core.Utils;

var argonFactory = new Argon2ServiceFactory();
IArgon2Service argon2 = argonFactory.CreateArgon2Service();

byte[] password = "correct horse".GetUtf8Bytes();
byte[] salt = RandomUtils.GenerateRandomBytes(16); // random, unique per password

byte[] key = argon2.DeriveKey(
    password,
    salt,
    iterations: 3,             // time cost (passes over memory)
    memorySizeKb: 65536,       // 64 MiB
    degreeOfParallelism: 4,    // lanes
    keySizeBytes: 32,          // 256-bit key
    variant: Argon2Variant.Argon2id,
    version: Argon2Version.Version13);

// key is 32 bytes. Store `salt` alongside the ciphertext so `key` can be re-derived later.
```

### HKDF: a key from a secret

Derive a 32-byte key from a shared secret with HKDF-SHA256, in one call. The salt and the label are both optional, and both are stated: pass `null` for the one you do not use.

```csharp
using Enigma.Core.Extensions;
using Enigma.Core.KeyDerivation;
using Enigma.Core.Utils;

var hkdfFactory = new HkdfServiceFactory();
IHkdfService hkdf = hkdfFactory.CreateHkdfService();

byte[] sharedSecret = RandomUtils.GenerateRandomBytes(32); // stands for the result of a key exchange
byte[] salt = RandomUtils.GenerateRandomBytes(32);         // optional, not secret; null when there is none
byte[] info = "my-app/v1/file-encryption".GetUtf8Bytes();  // what the key is for

byte[] key = hkdf.DeriveKey(
    sharedSecret,
    salt,
    info,
    keySizeBytes: 32,      // 256-bit key
    hash: HkdfHash.Sha256);

// key is 32 bytes. The same secret, salt, label and hash always give the same key.
```

### HKDF: several keys from one secret

Extract once, then expand once per purpose. Each label gives a key that tells nothing about the others.

```csharp
using Enigma.Core.Extensions;
using Enigma.Core.KeyDerivation;
using Enigma.Core.Utils;

IHkdfService hkdf = new HkdfServiceFactory().CreateHkdfService();

byte[] masterSecret = RandomUtils.GenerateRandomBytes(32); // stands for a secret you already hold

// Step 1, once: a pseudorandom key, 32 bytes with the default SHA-256.
byte[] pseudorandomKey = hkdf.Extract(masterSecret, salt: null);

// Step 2, once per key.
byte[] encryptionKey = hkdf.Expand(pseudorandomKey, "my-app/v1/encryption".GetUtf8Bytes(), keySizeBytes: 32);
byte[] authenticationKey = hkdf.Expand(pseudorandomKey, "my-app/v1/authentication".GetUtf8Bytes(), keySizeBytes: 64);

// Both steps take the same hash: here the default.
```

### A password, then HKDF

HKDF does not replace Argon2 or PBKDF2 for a password: it is fast, so it would let an attacker try passwords quickly. Stretch the password once, then let HKDF give each purpose its own key.

```csharp
using Enigma.Core.Extensions;
using Enigma.Core.KeyDerivation;
using Enigma.Core.Utils;

IArgon2Service argon2 = new Argon2ServiceFactory().CreateArgon2Service();
IHkdfService hkdf = new HkdfServiceFactory().CreateHkdfService();

byte[] password = "correct horse".GetUtf8Bytes();
byte[] salt = RandomUtils.GenerateRandomBytes(16); // random, unique per password

// The slow step, once: each guess at the password costs a full Argon2id computation.
byte[] stretched = argon2.DeriveKey(
    password,
    salt,
    iterations: 3,
    memorySizeKb: 65536,
    degreeOfParallelism: 4,
    keySizeBytes: 32);

// The fast step, once per key. The Argon2 salt already made `stretched` unique, so HKDF needs none.
byte[] encryptionKey = hkdf.DeriveKey(stretched, salt: null, info: "my-app/v1/encryption".GetUtf8Bytes(), keySizeBytes: 32);
byte[] authenticationKey = hkdf.DeriveKey(stretched, salt: null, info: "my-app/v1/authentication".GetUtf8Bytes(), keySizeBytes: 32);

// Store `salt` and the Argon2 cost parameters; the labels are part of your format.
```

## Notes

### Cost parameters

Cost parameters are the whole point of a password KDF: tune them as high as your latency budget allows so that each guess an attacker makes is expensive, then keep them constant so the key re-derives identically.

- **PBKDF2** — `iterations` is the work factor. As a floor, OWASP recommends **at least 600,000 iterations** for PBKDF2-HMAC-SHA256 (2023 guidance). Raising the iteration count is the primary lever; a stronger PRF (`HmacSha512`) is a secondary consideration. Both `iterations` and `keySizeBytes` must be greater than zero, otherwise `DeriveKey` throws `System.ArgumentException`.
- **Argon2** — three independent costs. RFC 9106's second recommended option is `iterations = 3`, `memorySizeKb = 65536` (64 MiB) and `degreeOfParallelism = 4`. Memory cost is what makes Argon2 hard to parallelize on GPUs, so prefer raising `memorySizeKb` where your hardware allows. `Argon2Variant.Argon2id` and `Argon2Version.Version13` are the recommended defaults. Each of `iterations`, `memorySizeKb`, `degreeOfParallelism` and `keySizeBytes` must be greater than zero, otherwise `DeriveKey` throws `System.ArgumentException`.

For both password services, `password` and `salt` must be non-null, otherwise `DeriveKey` throws `System.ArgumentNullException`.

### HKDF

- **Not for passwords.** HKDF has no cost parameter. Applied to a password directly, it lets an attacker try guesses at the speed of an HMAC. Use it after Argon2 or PBKDF2, as in the last sample.
- **One label per key.** The label is what separates the keys derived from one secret, so give each purpose its own, with the name of your application and a version in it. The length is not part of the derivation: with the same inputs, a 16-byte key is the beginning of a 32-byte one. Never derive two keys that differ only in length.
- **Salt.** A random salt is the stronger choice when the same secret may be used elsewhere, and it can be stored in clear. When the input is already a uniformly random key, or is unique thanks to an earlier salt, `null` is fine.
- **`Expand` on its own** is for a pseudorandom key: the result of `Extract`, or a uniformly random key at least as long as the output of the hash. Input that is not uniform, such as a Diffie-Hellman shared secret, goes through `Extract` or `DeriveKey`. Pass the same `HkdfHash` to both steps.
- **Limits.** `keySizeBytes` must be from 1 to 255 times the output size of the hash (the table above), otherwise `DeriveKey` and `Expand` throw `System.ArgumentOutOfRangeException`. A `null` `inputKeyMaterial` or `pseudorandomKey` throws `System.ArgumentNullException`, and a pseudorandom key shorter than the output of the hash throws `System.ArgumentException`. An empty `inputKeyMaterial` is accepted, as RFC 5869 allows.
- **Lifetime.** The service neither modifies nor clears the arrays it is given, and it keeps nothing between calls. The keys it returns, the pseudorandom key included, are yours to clear once they are no longer needed.

### Password lifetime

Neither password service mutates or clears the `password` array — it is read as-is and left untouched. The caller owns the password's lifetime, including zeroing the buffer once it is no longer needed if your threat model calls for it. Because the same salt is required to re-derive the same key, persist the salt (it need not be secret) even though the derived key and the password itself should not be stored.

### Re-derivation and record fields

To verify a password or decrypt data later, re-run `DeriveKey` with the identical password, salt and cost parameters — the derivation is deterministic. Persist the salt and every cost parameter (for PBKDF2: the iteration count and PRF; for Argon2: iterations, memory size, parallelism, variant and version) alongside the protected data so a future call reproduces the same key. For HKDF, that is the salt when there is one and the hash; the labels are usually constants of your format.
