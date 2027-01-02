using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Enigma.Core.KeyDerivation;
using Xunit;
using static Enigma.Core.UnitTests.KeyDerivation.HkdfTestData;

namespace Enigma.Core.UnitTests.KeyDerivation;

/// <summary>
/// HKDF against .NET's own implementation, <see cref="HKDF"/>, which shares no code with BouncyCastle. It covers what
/// the published vectors do not: SHA-384 and SHA-512, every length around a block boundary and the longest one, an
/// empty input, and a salt longer than the block of the hash, which HMAC hashes before use.
/// </summary>
public class HkdfReferenceTests
{
    // Input key material, salt, info.
    private static readonly (byte[] InputKeyMaterial, byte[]? Salt, byte[]? Info)[] Inputs =
    [
        (Bytes(32, seed: 1), Bytes(16, seed: 2), Bytes(21, seed: 3)),
        (Bytes(32, seed: 4), null, null),
        (Bytes(22, seed: 5), Array.Empty<byte>(), Array.Empty<byte>()),
        (Array.Empty<byte>(), Bytes(32, seed: 6), Bytes(5, seed: 7)),
        (Bytes(300, seed: 8), Bytes(200, seed: 9), Bytes(500, seed: 10)),
    ];

    /// <summary>Each hash with the lengths where an off-by-one would show: around one block, two blocks, and the limit.</summary>
    public static IEnumerable<object[]> HashesAndKeySizes()
        => from hash in Enum.GetValues<HkdfHash>()
           let size = HashSize(hash)
           from keySize in new[] { 1, size - 1, size, size + 1, 2 * size, (2 * size) + 1, MaxKeySize(hash) - 1, MaxKeySize(hash) }
           select new object[] { hash, keySize };

    [Theory]
    [MemberData(nameof(HashesAndKeySizes))]
    public void DeriveKey_AgreesWithDotNet(HkdfHash hash, int keySizeBytes)
    {
        var service = Service();

        foreach (var (inputKeyMaterial, salt, info) in Inputs)
        {
            var expected = HKDF.DeriveKey(NameOf(hash), inputKeyMaterial, keySizeBytes, salt, info);

            Assert.Equal(expected, service.DeriveKey(inputKeyMaterial, salt, info, keySizeBytes, hash));
        }
    }

    [Theory]
    [MemberData(nameof(Hashes), MemberType = typeof(HkdfTestData))]
    public void Extract_AgreesWithDotNet(HkdfHash hash)
    {
        var service = Service();

        foreach (var (inputKeyMaterial, salt, _) in Inputs)
        {
            var expected = HKDF.Extract(NameOf(hash), inputKeyMaterial, salt);

            Assert.Equal(expected, service.Extract(inputKeyMaterial, salt, hash));
        }
    }

    [Theory]
    [MemberData(nameof(HashesAndKeySizes))]
    public void Expand_AgreesWithDotNet(HkdfHash hash, int keySizeBytes)
    {
        var service = Service();
        var size = HashSize(hash);

        // A pseudorandom key of exactly HashLen bytes, a longer one, and one longer than the block of the hash.
        foreach (var pseudorandomKey in new[] { Bytes(size, seed: 11), Bytes(size + 13, seed: 12), Bytes(200, seed: 13) })
        {
            foreach (var (_, _, info) in Inputs)
            {
                var expected = HKDF.Expand(NameOf(hash), pseudorandomKey, keySizeBytes, info);

                Assert.Equal(expected, service.Expand(pseudorandomKey, info, keySizeBytes, hash));
            }
        }
    }

    private static HashAlgorithmName NameOf(HkdfHash hash) => hash switch
    {
        HkdfHash.Sha256 => HashAlgorithmName.SHA256,
        HkdfHash.Sha384 => HashAlgorithmName.SHA384,
        HkdfHash.Sha512 => HashAlgorithmName.SHA512,
        HkdfHash.Sha1 => HashAlgorithmName.SHA1,
        _ => throw new ArgumentOutOfRangeException(nameof(hash), hash, "No .NET name recorded for this hash."),
    };
}
