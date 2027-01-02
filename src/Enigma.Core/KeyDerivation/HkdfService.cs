using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;

namespace Enigma.Core.KeyDerivation;

/// <summary>
/// Derives keys with HKDF (RFC 5869), the HMAC-based extract-and-expand key derivation function. Uses
/// BouncyCastle's <c>HkdfBytesGenerator</c> and <c>HMac</c> internally; the backing digest is selected by
/// <see cref="HkdfHash"/> and never surfaces on the public API.
/// </summary>
/// <remarks>
/// The arrays passed in are caller-owned: they are read as-is and never modified or cleared, and neither are
/// the keys returned. The caller is responsible for clearing sensitive material when done. A single instance
/// holds no per-call state and is safe to reuse, also from several threads at once.
/// </remarks>
public sealed class HkdfService : IHkdfService
{
    // RFC 5869 section 2.3: the output is at most 255 blocks of the hash's output size.
    private const int MaxOutputBlocks = 255;

    /// <inheritdoc />
    public byte[] DeriveKey(
        byte[] inputKeyMaterial,
        byte[]? salt,
        byte[]? info,
        int keySizeBytes,
        HkdfHash hash = HkdfHash.Sha256)
    {
        if (inputKeyMaterial is null) throw new ArgumentNullException(nameof(inputKeyMaterial));

        var digest = CreateDigest(hash);
        ValidateKeySize(keySizeBytes, digest.GetDigestSize());

        // HkdfParameters treats a null or empty salt as HashLen zero bytes and a null info as empty, which
        // is what RFC 5869 section 2.2 specifies and what Extract does below.
        return Generate(digest, new HkdfParameters(inputKeyMaterial, salt, info), keySizeBytes);
    }

    /// <inheritdoc />
    public byte[] Extract(
        byte[] inputKeyMaterial,
        byte[]? salt,
        HkdfHash hash = HkdfHash.Sha256)
    {
        if (inputKeyMaterial is null) throw new ArgumentNullException(nameof(inputKeyMaterial));

        // BouncyCastle's generator keeps its extract step private, so this is the step itself:
        // PRK = HMAC-Hash(salt, IKM), with the salt as the HMAC key (RFC 5869 section 2.2).
        var mac = new HMac(CreateDigest(hash));
        var hashSize = mac.GetMacSize();
        mac.Init(new KeyParameter(salt is null || salt.Length == 0 ? new byte[hashSize] : salt));
        mac.BlockUpdate(inputKeyMaterial, 0, inputKeyMaterial.Length);

        var pseudorandomKey = new byte[hashSize];
        mac.DoFinal(pseudorandomKey, 0);
        return pseudorandomKey;
    }

    /// <inheritdoc />
    public byte[] Expand(
        byte[] pseudorandomKey,
        byte[]? info,
        int keySizeBytes,
        HkdfHash hash = HkdfHash.Sha256)
    {
        if (pseudorandomKey is null) throw new ArgumentNullException(nameof(pseudorandomKey));

        var digest = CreateDigest(hash);
        var hashSize = digest.GetDigestSize();

        // RFC 5869 section 2.3 requires at least HashLen bytes. HMAC itself takes a key of any length, so
        // without this check a truncated key would give an output that looks valid.
        if (pseudorandomKey.Length < hashSize)
            throw new ArgumentException(
                $"The pseudorandom key must be at least {hashSize} bytes long, the output size of the hash.",
                nameof(pseudorandomKey));
        ValidateKeySize(keySizeBytes, hashSize);

        return Generate(digest, HkdfParameters.SkipExtractParameters(pseudorandomKey, info), keySizeBytes);
    }

    private static byte[] Generate(IDigest digest, HkdfParameters parameters, int keySizeBytes)
    {
        var generator = new HkdfBytesGenerator(digest);
        generator.Init(parameters);

        var key = new byte[keySizeBytes];
        generator.GenerateBytes(key, 0, key.Length);
        return key;
    }

    // Checked here so that the limit is reported as an argument error: past it, BouncyCastle throws its own
    // DataLengthException, which must not reach the caller.
    private static void ValidateKeySize(int keySizeBytes, int hashSize)
    {
        var maxKeySize = MaxOutputBlocks * hashSize;
        if (keySizeBytes <= 0 || keySizeBytes > maxKeySize)
            throw new ArgumentOutOfRangeException(
                nameof(keySizeBytes),
                keySizeBytes,
                $"Key size must be between 1 and {maxKeySize} bytes, 255 times the output size of the hash.");
    }

    // Maps the BC-free hash enum to the internal BouncyCastle digest that backs the HMAC. Keeping this
    // switch private is what lets the digest types stay off the public surface.
    private static IDigest CreateDigest(HkdfHash hash) => hash switch
    {
        HkdfHash.Sha256 => new Sha256Digest(),
        HkdfHash.Sha384 => new Sha384Digest(),
        HkdfHash.Sha512 => new Sha512Digest(),
        HkdfHash.Sha1 => new Sha1Digest(),
        _ => throw new ArgumentOutOfRangeException(nameof(hash), hash, "Unsupported HKDF hash."),
    };
}
