using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Enigma.Core.KeyDerivation;
using Enigma.Core.UnitTests.Infrastructure;
using Xunit;
using static Enigma.Core.UnitTests.KeyDerivation.HkdfTestData;

namespace Enigma.Core.UnitTests.KeyDerivation;

/// <summary>
/// HKDF against known answers and against its own definition in RFC 5869.
/// </summary>
/// <remarks>
/// <c>hkdf.csv</c> holds the seven test cases of RFC 5869 appendix A as published: three for SHA-256, four for SHA-1.
/// The RFC has none for SHA-384 or SHA-512, so the file then repeats the inputs of A.1 to A.3 under those two hashes.
/// Their expected values were computed with an implementation that shares nothing with the library, Python's
/// <c>hmac</c> module, which also reproduces the seven published cases. <see cref="HkdfReferenceTests"/> checks all four
/// hashes against a third implementation, .NET's.
/// </remarks>
public class HkdfServiceTests
{
    private static readonly byte[] InputKeyMaterial = Bytes(32, seed: 1);
    private static readonly byte[] Salt = Bytes(16, seed: 2);
    private static readonly byte[] Info = "enigma-core/tests/hkdf"u8.ToArray();

    // Columns of hkdf.csv: vector, hash, ikm, salt, info, prk, okm. The first names the vector for the reader.
    private static IEnumerable<string[]> VectorRows() => CsvData.Rows("KeyDerivation", "hkdf.csv");

    private static HkdfHash HashOf(string[] row) => Enum.Parse<HkdfHash>(row[1]);

    public static IEnumerable<object[]> ExtractVectors()
        => VectorRows().Select(v => new object[] { HashOf(v), CsvData.Hex(v[2]), CsvData.Hex(v[3]), CsvData.Hex(v[5]) });

    public static IEnumerable<object[]> DeriveKeyVectors()
        => VectorRows().Select(v => new object[]
            { HashOf(v), CsvData.Hex(v[2]), CsvData.Hex(v[3]), CsvData.Hex(v[4]), CsvData.Hex(v[6]) });

    public static IEnumerable<object[]> ExpandVectors()
        => VectorRows().Select(v => new object[] { HashOf(v), CsvData.Hex(v[5]), CsvData.Hex(v[4]), CsvData.Hex(v[6]) });

    [Theory]
    [MemberData(nameof(ExtractVectors))]
    public void Extract_KnownVector_ReturnsPseudorandomKey(HkdfHash hash, byte[] inputKeyMaterial, byte[] salt, byte[] expected)
        => Assert.Equal(expected, Service().Extract(inputKeyMaterial, salt, hash));

    [Theory]
    [MemberData(nameof(DeriveKeyVectors))]
    public void DeriveKey_KnownVector_ReturnsOutputKey(
        HkdfHash hash, byte[] inputKeyMaterial, byte[] salt, byte[] info, byte[] expected)
        => Assert.Equal(expected, Service().DeriveKey(inputKeyMaterial, salt, info, expected.Length, hash));

    [Theory]
    [MemberData(nameof(ExpandVectors))]
    public void Expand_KnownVector_ReturnsOutputKey(HkdfHash hash, byte[] pseudorandomKey, byte[] info, byte[] expected)
        => Assert.Equal(expected, Service().Expand(pseudorandomKey, info, expected.Length, hash));

    // A hash added to the enum without a vector in hkdf.csv fails here, so nobody can forget to pin it.
    [Fact]
    public void KnownVectors_CoverEveryHash()
        => Assert.Equal(Enum.GetValues<HkdfHash>().Order(), VectorRows().Select(HashOf).Distinct().Order());

    // RFC 5869 section 2.1: HKDF is the expansion of the extraction.
    [Theory]
    [MemberData(nameof(Hashes), MemberType = typeof(HkdfTestData))]
    public void DeriveKey_EqualsExpandOfExtract(HkdfHash hash)
    {
        var service = Service();

        var pseudorandomKey = service.Extract(InputKeyMaterial, Salt, hash);
        var expanded = service.Expand(pseudorandomKey, Info, 100, hash);

        Assert.Equal(expanded, service.DeriveKey(InputKeyMaterial, Salt, Info, 100, hash));
    }

    // RFC 5869 section 2.2: a salt that is not provided is HashLen zero bytes. An empty one is the same HMAC key.
    [Theory]
    [MemberData(nameof(Hashes), MemberType = typeof(HkdfTestData))]
    public void DeriveKey_AbsentSalt_IsASaltOfZeroBytes(HkdfHash hash)
    {
        var service = Service();

        var withNull = service.DeriveKey(InputKeyMaterial, null, Info, 40, hash);

        Assert.Equal(withNull, service.DeriveKey(InputKeyMaterial, Array.Empty<byte>(), Info, 40, hash));
        Assert.Equal(withNull, service.DeriveKey(InputKeyMaterial, new byte[HashSize(hash)], Info, 40, hash));
        Assert.NotEqual(withNull, service.DeriveKey(InputKeyMaterial, Salt, Info, 40, hash));
    }

    [Theory]
    [MemberData(nameof(Hashes), MemberType = typeof(HkdfTestData))]
    public void Extract_AbsentSalt_IsASaltOfZeroBytes(HkdfHash hash)
    {
        var service = Service();

        var withNull = service.Extract(InputKeyMaterial, null, hash);

        Assert.Equal(withNull, service.Extract(InputKeyMaterial, Array.Empty<byte>(), hash));
        Assert.Equal(withNull, service.Extract(InputKeyMaterial, new byte[HashSize(hash)], hash));
        Assert.NotEqual(withNull, service.Extract(InputKeyMaterial, Salt, hash));
    }

    [Theory]
    [MemberData(nameof(Hashes), MemberType = typeof(HkdfTestData))]
    public void NullInfo_IsAnEmptyInfo(HkdfHash hash)
    {
        var service = Service();
        var pseudorandomKey = service.Extract(InputKeyMaterial, Salt, hash);

        Assert.Equal(
            service.DeriveKey(InputKeyMaterial, Salt, Array.Empty<byte>(), 40, hash),
            service.DeriveKey(InputKeyMaterial, Salt, null, 40, hash));
        Assert.Equal(
            service.Expand(pseudorandomKey, Array.Empty<byte>(), 40, hash),
            service.Expand(pseudorandomKey, null, 40, hash));
        Assert.NotEqual(
            service.DeriveKey(InputKeyMaterial, Salt, Info, 40, hash),
            service.DeriveKey(InputKeyMaterial, Salt, null, 40, hash));
    }

    [Theory]
    [MemberData(nameof(Hashes), MemberType = typeof(HkdfTestData))]
    public void Extract_ReturnsAKeyOfTheHashSize(HkdfHash hash)
        => Assert.Equal(HashSize(hash), Service().Extract(InputKeyMaterial, Salt, hash).Length);

    [Fact]
    public void DefaultHash_IsSha256()
    {
        var service = Service();
        var pseudorandomKey = service.Extract(InputKeyMaterial, Salt);

        Assert.Equal(service.DeriveKey(InputKeyMaterial, Salt, Info, 32, HkdfHash.Sha256), service.DeriveKey(InputKeyMaterial, Salt, Info, 32));
        Assert.Equal(service.Extract(InputKeyMaterial, Salt, HkdfHash.Sha256), pseudorandomKey);
        Assert.Equal(service.Expand(pseudorandomKey, Info, 32, HkdfHash.Sha256), service.Expand(pseudorandomKey, Info, 32));
        Assert.Equal(default, HkdfHash.Sha256);
    }

    // Each hash is wired to its own digest: the same inputs give four different keys.
    [Fact]
    public void DeriveKey_DifferentHashes_ProduceDifferentKeys()
    {
        var service = Service();

        var keys = Enum.GetValues<HkdfHash>()
            .Select(hash => Convert.ToHexString(service.DeriveKey(InputKeyMaterial, Salt, Info, 20, hash)))
            .ToList();

        Assert.Equal(keys.Count, keys.Distinct().Count());
    }

    // What the label is for: one secret, one key per purpose.
    [Fact]
    public void DeriveKey_DifferentInfo_ProducesUnrelatedKeys()
    {
        var service = Service();

        var entries = service.DeriveKey(InputKeyMaterial, Salt, "vault/v1/entries"u8.ToArray(), 32);
        var attachments = service.DeriveKey(InputKeyMaterial, Salt, "vault/v1/attachments"u8.ToArray(), 32);

        Assert.NotEqual(entries, attachments);
        Assert.Equal(entries, service.DeriveKey(InputKeyMaterial, Salt, "vault/v1/entries"u8.ToArray(), 32));
    }

    // The property the documentation warns about: the length is not part of the derivation, so two keys that differ
    // only in length are not independent.
    [Fact]
    public void DeriveKey_ShorterKey_IsTheBeginningOfALongerOne()
    {
        var service = Service();

        var shorter = service.DeriveKey(InputKeyMaterial, Salt, Info, 16);
        var longer = service.DeriveKey(InputKeyMaterial, Salt, Info, 80);

        Assert.Equal(shorter, longer[..16]);
    }

    // RFC 5869 puts no lower bound on the input: protocols such as Noise extract with an empty input and a secret salt.
    [Theory]
    [MemberData(nameof(Hashes), MemberType = typeof(HkdfTestData))]
    public void EmptyInputKeyMaterial_IsAccepted(HkdfHash hash)
    {
        var service = Service();

        var pseudorandomKey = service.Extract(Array.Empty<byte>(), Salt, hash);
        var key = service.DeriveKey(Array.Empty<byte>(), Salt, Info, 48, hash);

        Assert.Equal(HashSize(hash), pseudorandomKey.Length);
        Assert.Equal(service.Expand(pseudorandomKey, Info, 48, hash), key);
    }

    // The caller owns its arrays: no call may modify or clear them.
    [Theory]
    [MemberData(nameof(Hashes), MemberType = typeof(HkdfTestData))]
    public void Calls_DoNotModifyTheirInputs(HkdfHash hash)
    {
        var service = Service();
        var inputKeyMaterial = (byte[])InputKeyMaterial.Clone();
        var salt = (byte[])Salt.Clone();
        var info = (byte[])Info.Clone();

        var pseudorandomKey = service.Extract(inputKeyMaterial, salt, hash);
        var pseudorandomKeyBefore = (byte[])pseudorandomKey.Clone();
        service.DeriveKey(inputKeyMaterial, salt, info, 70, hash);
        service.Expand(pseudorandomKey, info, 70, hash);

        Assert.Equal(InputKeyMaterial, inputKeyMaterial);
        Assert.Equal(Salt, salt);
        Assert.Equal(Info, info);
        Assert.Equal(pseudorandomKeyBefore, pseudorandomKey);
    }

    // The caller may clear a returned key: it must not be an array the service or another caller still holds.
    [Fact]
    public void Calls_ReturnANewArrayEachTime()
    {
        var service = Service();
        var pseudorandomKey = service.Extract(InputKeyMaterial, Salt);

        Assert.NotSame(service.DeriveKey(InputKeyMaterial, Salt, Info, 32), service.DeriveKey(InputKeyMaterial, Salt, Info, 32));
        Assert.NotSame(pseudorandomKey, service.Extract(InputKeyMaterial, Salt));
        Assert.NotSame(service.Expand(pseudorandomKey, Info, 32), service.Expand(pseudorandomKey, Info, 32));
        // A pseudorandom key of exactly the requested size must not come back as the key itself.
        Assert.NotSame(pseudorandomKey, service.Expand(pseudorandomKey, Info, pseudorandomKey.Length));
    }

    // One instance holds no state between calls, so it can be registered once and shared.
    [Fact]
    public void DeriveKey_ParallelCallsOnOneInstance_GiveTheSameKeys()
    {
        const int calls = 256;
        var service = Service();
        var hashes = Enum.GetValues<HkdfHash>();

        byte[] Derive(int i) => service.DeriveKey(InputKeyMaterial, Salt, Bytes(i % 7, seed: i), 1 + (i % 150), hashes[i % hashes.Length]);

        var expected = Enumerable.Range(0, calls).Select(i => Convert.ToHexString(Derive(i))).ToArray();
        var actual = new string[calls];
        Parallel.For(0, calls, i => actual[i] = Convert.ToHexString(Derive(i)));

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void CreateHkdfService_ReturnsTheHkdfService()
    {
        IHkdfServiceFactory factory = new HkdfServiceFactory();

        Assert.IsType<HkdfService>(factory.CreateHkdfService());
    }
}
