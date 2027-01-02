using System;
using System.Collections.Generic;
using System.Linq;
using Enigma.Core.KeyDerivation;

namespace Enigma.Core.UnitTests.KeyDerivation;

/// <summary>
/// What the HKDF test classes share: the service under test, the hashes as theory data, and the output size of each
/// hash, written out here rather than asked of the code under test.
/// </summary>
internal static class HkdfTestData
{
    internal static IHkdfService Service() => new HkdfServiceFactory().CreateHkdfService();

    /// <summary>Every <see cref="HkdfHash"/> value, one theory row each.</summary>
    public static IEnumerable<object[]> Hashes()
        => Enum.GetValues<HkdfHash>().Select(hash => new object[] { hash });

    /// <summary>HashLen of RFC 5869, in bytes.</summary>
    internal static int HashSize(HkdfHash hash) => hash switch
    {
        HkdfHash.Sha256 => 32,
        HkdfHash.Sha384 => 48,
        HkdfHash.Sha512 => 64,
        HkdfHash.Sha1 => 20,
        _ => throw new ArgumentOutOfRangeException(nameof(hash), hash, "No size recorded for this hash."),
    };

    /// <summary>The longest key HKDF can derive with the hash: 255 blocks (RFC 5869 section 2.3).</summary>
    internal static int MaxKeySize(HkdfHash hash) => 255 * HashSize(hash);

    /// <summary>A fixed, non-repeating byte pattern: the same <paramref name="seed"/> always gives the same bytes.</summary>
    internal static byte[] Bytes(int count, int seed)
        => Enumerable.Range(0, count).Select(i => (byte)((i * 151) + (seed * 59) + (i >> 8))).ToArray();
}
