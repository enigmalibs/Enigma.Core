using Enigma.Core.Encoding;
using Enigma.Core.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Core.UnitTests.Encoding;

/// <summary>
/// Principle 1, scoped to <c>Enigma.Core.Encoding</c>: Base64 and Hex use the BouncyCastle
/// encoders internally, so this guard proves the backend never leaks. It walks every exported type
/// in the <c>Enigma.Core.Encoding</c> namespace and fails if any <c>Org.BouncyCastle.*</c> type
/// appears on a base type, implemented interface, exposed method return/parameter, constructor
/// parameter, or exposed field. (The assembly-wide <c>BouncyCastleIsolationTests</c> covers the same
/// property for the whole surface; this one ties the guarantee directly to the Encoding acceptance
/// criterion.)
/// </summary>
public class EncodingBouncyCastleIsolationTests
{
    private const string EncodingNamespace = "Enigma.Core.Encoding";

    [Fact]
    public void NoEncodingType_ExposesBouncyCastleType()
    {
        var encodingTypes = BouncyCastleIsolation.ExportedTypes(EncodingNamespace);

        // Sanity: the reflection scope actually found the Encoding surface.
        Assert.Contains(typeof(Base64Service), encodingTypes);
        Assert.Contains(typeof(HexService), encodingTypes);
        Assert.Contains(typeof(Base32Service), encodingTypes);

        BouncyCastleIsolation.AssertNoLeak(encodingTypes);
    }
}
