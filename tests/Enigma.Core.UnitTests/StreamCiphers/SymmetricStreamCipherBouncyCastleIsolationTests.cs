using Enigma.Core.Symmetric.StreamCiphers;
using Enigma.Core.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Core.UnitTests.StreamCiphers;

/// <summary>
/// Principle 1, scoped to <c>Enigma.Core.Symmetric.StreamCiphers</c>: the stream-cipher service wraps the
/// BouncyCastle engines internally, so this guard proves the backend never leaks. It walks every exported
/// type in the namespace and fails if any <c>Org.BouncyCastle.*</c> type appears on a base type,
/// implemented interface, exposed method return/parameter, constructor parameter, or exposed field.
/// </summary>
public class SymmetricStreamCipherBouncyCastleIsolationTests
{
    private const string StreamCipherNamespace = "Enigma.Core.Symmetric.StreamCiphers";

    [Fact]
    public void NoStreamCipherType_ExposesBouncyCastleType()
    {
        var types = BouncyCastleIsolation.ExportedTypes(StreamCipherNamespace);

        Assert.Contains(typeof(StreamCipherService), types);
        Assert.Contains(typeof(StreamCipherServiceFactory), types);

        BouncyCastleIsolation.AssertNoLeak(types);
    }
}
