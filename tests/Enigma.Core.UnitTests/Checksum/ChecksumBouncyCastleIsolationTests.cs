using System.Linq;
using System.Reflection;
using Enigma.Core.Checksum;
using Enigma.Core.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Core.UnitTests.Checksum;

/// <summary>
/// Principle 1, scoped to <c>Enigma.Core.Checksum</c>: the CRC engine is hand-written and references
/// BouncyCastle nowhere at all, so this guard is trivially satisfied today. It is here to keep it
/// that way — it walks every exported type in the <c>Enigma.Core.Checksum</c> namespace and fails if
/// any <c>Org.BouncyCastle.*</c> type appears on a base type, implemented interface, exposed method
/// return/parameter, constructor parameter, or exposed field. (The assembly-wide
/// <c>BouncyCastleIsolationTests</c> covers the same property for the whole surface; this one ties
/// the guarantee directly to the Checksum acceptance criterion.)
/// </summary>
public class ChecksumBouncyCastleIsolationTests
{
    private const string ChecksumNamespace = "Enigma.Core.Checksum";

    [Fact]
    public void NoChecksumType_ExposesBouncyCastleType()
    {
        var checksumTypes = BouncyCastleIsolation.ExportedTypes(ChecksumNamespace);

        // Sanity: the reflection scope actually found the Checksum surface.
        Assert.Contains(typeof(Crc16Service), checksumTypes);
        Assert.Contains(typeof(Crc32Service), checksumTypes);
        Assert.Contains(typeof(ChecksumServiceFactory), checksumTypes);

        BouncyCastleIsolation.AssertNoLeak(checksumTypes);
    }

    // The engine's parameter sets and lookup tables are implementation detail: a consumer must not be
    // able to construct a checksum service except through the factory.
    [Fact]
    public void ChecksumInternals_AreNotExported()
    {
        var exported = typeof(IChecksumService).Assembly
            .GetExportedTypes()
            .Where(t => t.Namespace == ChecksumNamespace)
            .Select(t => t.Name)
            .ToList();

        Assert.DoesNotContain("CrcParameters", exported);
        Assert.DoesNotContain("CrcTable", exported);

        Assert.Empty(typeof(Crc16Service).GetConstructors(BindingFlags.Public | BindingFlags.Instance));
        Assert.Empty(typeof(Crc32Service).GetConstructors(BindingFlags.Public | BindingFlags.Instance));
    }
}
