using Enigma.Core.Hashing.Hash;
using Enigma.Core.Hashing.Hmac;
using Enigma.Core.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Core.UnitTests.Hashing;

/// <summary>
/// Principle 1, scoped to the Hashing surface: the Hash and HMAC services drive BouncyCastle digests
/// and MACs internally (the old public <c>Func&lt;IDigest&gt;</c> constructors were removed), so this
/// guard proves the backend never leaks. It walks every exported type in the
/// <c>Enigma.Core.Hashing.Hash</c> and <c>Enigma.Core.Hashing.Hmac</c> namespaces and fails if any
/// <c>Org.BouncyCastle.*</c> type appears on a base type, implemented interface, exposed method
/// return/parameter, constructor parameter, or exposed field. (The assembly-wide
/// <c>BouncyCastleIsolationTests</c> covers the same property for the whole surface; this ties the
/// guarantee to the hashing acceptance criterion.)
/// </summary>
public class HashingBouncyCastleIsolationTests
{
    private static readonly string[] HashingNamespaces =
        ["Enigma.Core.Hashing.Hash", "Enigma.Core.Hashing.Hmac"];

    [Fact]
    public void NoHashingType_ExposesBouncyCastleType()
    {
        var hashingTypes = BouncyCastleIsolation.ExportedTypes(HashingNamespaces);

        // Sanity: the reflection scope actually found the hashing surface.
        Assert.Contains(typeof(HashService), hashingTypes);
        Assert.Contains(typeof(HashServiceFactory), hashingTypes);
        Assert.Contains(typeof(HmacService), hashingTypes);
        Assert.Contains(typeof(HmacServiceFactory), hashingTypes);

        BouncyCastleIsolation.AssertNoLeak(hashingTypes);
    }
}
