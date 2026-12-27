using Enigma.Core.Asymmetric.Pqc;
using Enigma.Core.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Core.UnitTests.Pqc;

/// <summary>
/// Principle 1, scoped to <c>Enigma.Core.Asymmetric.Pqc</c>: the ML-DSA / ML-KEM services hide BouncyCastle
/// behind raw <see cref="byte"/> arrays, the parameter-set enums and the named value tuples, so this guard walks
/// every exported type in the namespace and fails if any <c>Org.BouncyCastle.*</c> type appears on a base type,
/// implemented interface, exposed method return/parameter, constructor parameter, or exposed field. It is the
/// enforcement behind acceptance criterion 2.
/// </summary>
public class PqcBouncyCastleIsolationTests
{
    private const string PqcNamespace = "Enigma.Core.Asymmetric.Pqc";

    [Fact]
    public void NoPqcType_ExposesBouncyCastleType()
    {
        var types = BouncyCastleIsolation.ExportedTypes(PqcNamespace);

        // Sanity: the concrete services, factories and enums are all in scope.
        Assert.Contains(typeof(MLDsaService), types);
        Assert.Contains(typeof(MLDsaServiceFactory), types);
        Assert.Contains(typeof(MLKemService), types);
        Assert.Contains(typeof(MLKemServiceFactory), types);
        Assert.Contains(typeof(MLDsaParameterSet), types);
        Assert.Contains(typeof(MLKemParameterSet), types);

        BouncyCastleIsolation.AssertNoLeak(types);
    }
}
