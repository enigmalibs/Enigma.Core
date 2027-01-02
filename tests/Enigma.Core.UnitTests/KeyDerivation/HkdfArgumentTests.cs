using System;
using System.Collections.Generic;
using System.Linq;
using Enigma.Core.KeyDerivation;
using Xunit;
using static Enigma.Core.UnitTests.KeyDerivation.HkdfTestData;

namespace Enigma.Core.UnitTests.KeyDerivation;

/// <summary>
/// What HKDF refuses, and how: each failure is an argument exception of the documented type that names the parameter.
/// <c>Assert.Throws</c> matches the exact type, so these tests also show that no BouncyCastle exception reaches the caller.
/// </summary>
public class HkdfArgumentTests
{
    private static readonly byte[] InputKeyMaterial = Bytes(32, seed: 1);
    private static readonly byte[] Salt = Bytes(16, seed: 2);
    private static readonly byte[] Info = Bytes(8, seed: 3);

    /// <summary>Each hash with key sizes below 1 and above its limit of 255 blocks.</summary>
    public static IEnumerable<object[]> HashesAndInvalidKeySizes()
        => from hash in Enum.GetValues<HkdfHash>()
           from keySize in new[] { 0, -1, int.MinValue, MaxKeySize(hash) + 1, int.MaxValue }
           select new object[] { hash, keySize };

    [Fact]
    public void DeriveKey_NullInputKeyMaterial_Throws()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => Service().DeriveKey(null!, Salt, Info, 32));
        Assert.Equal("inputKeyMaterial", ex.ParamName);
    }

    [Fact]
    public void Extract_NullInputKeyMaterial_Throws()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => Service().Extract(null!, Salt));
        Assert.Equal("inputKeyMaterial", ex.ParamName);
    }

    [Fact]
    public void Expand_NullPseudorandomKey_Throws()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => Service().Expand(null!, Info, 32));
        Assert.Equal("pseudorandomKey", ex.ParamName);
    }

    [Theory]
    [MemberData(nameof(HashesAndInvalidKeySizes))]
    public void DeriveKey_KeySizeOutOfRange_Throws(HkdfHash hash, int keySizeBytes)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => Service().DeriveKey(InputKeyMaterial, Salt, Info, keySizeBytes, hash));
        Assert.Equal("keySizeBytes", ex.ParamName);
        Assert.Equal(keySizeBytes, ex.ActualValue);
    }

    [Theory]
    [MemberData(nameof(HashesAndInvalidKeySizes))]
    public void Expand_KeySizeOutOfRange_Throws(HkdfHash hash, int keySizeBytes)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => Service().Expand(Bytes(HashSize(hash), seed: 4), Info, keySizeBytes, hash));
        Assert.Equal("keySizeBytes", ex.ParamName);
        Assert.Equal(keySizeBytes, ex.ActualValue);
    }

    // The limit itself is a valid size: 255 blocks, each of them produced.
    [Theory]
    [MemberData(nameof(Hashes), MemberType = typeof(HkdfTestData))]
    public void LongestKey_IsDerived(HkdfHash hash)
    {
        var service = Service();
        var size = HashSize(hash);

        var derived = service.DeriveKey(InputKeyMaterial, Salt, Info, MaxKeySize(hash), hash);
        var expanded = service.Expand(service.Extract(InputKeyMaterial, Salt, hash), Info, MaxKeySize(hash), hash);

        Assert.Equal(MaxKeySize(hash), derived.Length);
        Assert.Equal(derived, expanded);
        // The 255th block is there, and is not a repeat of the 254th.
        Assert.NotEqual(derived[^size..], derived[^(2 * size)..^size]);
    }

    // RFC 5869 section 2.3: the pseudorandom key is at least HashLen bytes. A shorter one would still give an output.
    [Theory]
    [MemberData(nameof(Hashes), MemberType = typeof(HkdfTestData))]
    public void Expand_PseudorandomKeyShorterThanTheHash_Throws(HkdfHash hash)
    {
        foreach (var length in new[] { 0, 1, HashSize(hash) - 1 })
        {
            var ex = Assert.Throws<ArgumentException>(() => Service().Expand(new byte[length], Info, 32, hash));
            Assert.Equal("pseudorandomKey", ex.ParamName);
        }
    }

    // The pseudorandom key of one hash is too short for a longer one: mixing hashes up between the two steps is caught.
    [Fact]
    public void Expand_PseudorandomKeyOfAShorterHash_Throws()
    {
        var service = Service();
        var pseudorandomKey = service.Extract(InputKeyMaterial, Salt, HkdfHash.Sha256);

        var ex = Assert.Throws<ArgumentException>(() => service.Expand(pseudorandomKey, Info, 32, HkdfHash.Sha512));
        Assert.Equal("pseudorandomKey", ex.ParamName);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(-1)]
    [InlineData(int.MaxValue)]
    public void UndefinedHash_Throws(int value)
    {
        var service = Service();
        var hash = (HkdfHash)value;

        // A guard: the values above must stay outside the enum when a hash is added to it.
        Assert.False(Enum.IsDefined(hash));

        var calls = new Action[]
        {
            () => service.DeriveKey(InputKeyMaterial, Salt, Info, 32, hash),
            () => service.Extract(InputKeyMaterial, Salt, hash),
            () => service.Expand(Bytes(64, seed: 4), Info, 32, hash),
        };

        foreach (var call in calls)
        {
            var ex = Assert.Throws<ArgumentOutOfRangeException>(call);
            Assert.Equal("hash", ex.ParamName);
            Assert.Equal(hash, ex.ActualValue);
        }
    }
}
