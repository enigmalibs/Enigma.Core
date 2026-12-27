using Enigma.Core.Padding;
using Enigma.Core.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Core.UnitTests.Padding;

/// <summary>
/// Principle 1, scoped to <c>Enigma.Core.Padding</c>: the padders wrap the BouncyCastle padding
/// implementations internally, so this guard proves the backend never leaks. It walks every exported
/// type in the <c>Enigma.Core.Padding</c> namespace and fails if any <c>Org.BouncyCastle.*</c> type
/// appears on a base type, implemented interface, exposed method return/parameter, constructor
/// parameter, or exposed field. (The assembly-wide <c>BouncyCastleIsolationTests</c> covers the same
/// property for the whole surface; this one ties the guarantee directly to the Padding acceptance
/// criterion.)
/// </summary>
public class PaddingBouncyCastleIsolationTests
{
    private const string PaddingNamespace = "Enigma.Core.Padding";

    [Fact]
    public void NoPaddingType_ExposesBouncyCastleType()
    {
        var paddingTypes = BouncyCastleIsolation.ExportedTypes(PaddingNamespace);

        // Sanity: the reflection scope actually found the Padding surface.
        Assert.Contains(typeof(PaddingService), paddingTypes);
        Assert.Contains(typeof(NoPaddingService), paddingTypes);
        Assert.Contains(typeof(PaddingServiceFactory), paddingTypes);

        BouncyCastleIsolation.AssertNoLeak(paddingTypes);
    }
}
