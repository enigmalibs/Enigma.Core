using Enigma.Core.KeyDerivation;
using Enigma.Core.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Core.UnitTests.KeyDerivation;

/// <summary>
/// Principle 1, scoped to the KeyDerivation surface: <see cref="Pbkdf2Service"/>,
/// <see cref="Argon2Service"/> and <see cref="HkdfService"/> drive BouncyCastle's PBKDF2/Argon2/HKDF
/// generators, digests and parameter builders internally, so this guard proves the backend never
/// leaks. It walks every exported type in
/// the <c>Enigma.Core.KeyDerivation</c> namespace and fails if any <c>Org.BouncyCastle.*</c> type
/// appears on a base type, implemented interface, exposed method return/parameter, constructor
/// parameter, or exposed field. (The assembly-wide <c>BouncyCastleIsolationTests</c> covers the same
/// property for the whole surface; this ties the guarantee to the KeyDerivation acceptance criterion.)
/// </summary>
public class KeyDerivationBouncyCastleIsolationTests
{
    private const string KeyDerivationNamespace = "Enigma.Core.KeyDerivation";

    [Fact]
    public void NoKeyDerivationType_ExposesBouncyCastleType()
    {
        var keyDerivationTypes = BouncyCastleIsolation.ExportedTypes(KeyDerivationNamespace);

        // Sanity: the reflection scope actually found the KeyDerivation surface.
        Assert.Contains(typeof(Pbkdf2Service), keyDerivationTypes);
        Assert.Contains(typeof(Pbkdf2ServiceFactory), keyDerivationTypes);
        Assert.Contains(typeof(Argon2Service), keyDerivationTypes);
        Assert.Contains(typeof(Argon2ServiceFactory), keyDerivationTypes);
        Assert.Contains(typeof(HkdfService), keyDerivationTypes);
        Assert.Contains(typeof(HkdfServiceFactory), keyDerivationTypes);
        Assert.Contains(typeof(IHkdfService), keyDerivationTypes);
        Assert.Contains(typeof(IHkdfServiceFactory), keyDerivationTypes);
        Assert.Contains(typeof(HkdfHash), keyDerivationTypes);

        BouncyCastleIsolation.AssertNoLeak(keyDerivationTypes);
    }
}
