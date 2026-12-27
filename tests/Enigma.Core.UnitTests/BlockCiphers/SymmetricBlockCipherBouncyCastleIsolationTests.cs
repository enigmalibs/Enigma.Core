using System.Linq;
using Enigma.Core.Symmetric.BlockCiphers;
using Enigma.Core.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Core.UnitTests.BlockCiphers;

/// <summary>
/// Principle 1, scoped to <c>Enigma.Core.Symmetric.BlockCiphers</c>: the block-cipher services wrap the
/// BouncyCastle engines, modes, parameters and paddings internally, so this guard proves the backend
/// never leaks. It walks every exported type in the namespace and fails if any <c>Org.BouncyCastle.*</c>
/// type appears on a base type, implemented interface, exposed method return/parameter, constructor
/// parameter, or exposed field. The internal engine/padding/parameters factories are deliberately
/// <c>internal</c> (not exported), so they are outside this surface. (The assembly-wide
/// <c>BouncyCastleIsolationTests</c> covers the same property for the whole surface; this one ties the
/// guarantee directly to the block-cipher acceptance criterion.)
/// </summary>
public class SymmetricBlockCipherBouncyCastleIsolationTests
{
    private const string BlockCipherNamespace = "Enigma.Core.Symmetric.BlockCiphers";

    [Fact]
    public void NoBlockCipherType_ExposesBouncyCastleType()
    {
        var types = BouncyCastleIsolation.ExportedTypes(BlockCipherNamespace);

        // Sanity: the reflection scope actually found the block-cipher surface.
        Assert.Contains(typeof(BlockCipherService), types);
        Assert.Contains(typeof(BlockCipherServiceFactory), types);
        Assert.Contains(typeof(GcmMacSize), types);
        Assert.Contains(typeof(BlockCipherMode), types);

        // The internal wiring must NOT be exported.
        Assert.DoesNotContain("BlockCipherParametersFactory", types.Select(t => t.Name));

        BouncyCastleIsolation.AssertNoLeak(types);
    }
}
