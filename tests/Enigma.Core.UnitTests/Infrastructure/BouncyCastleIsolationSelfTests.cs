using System;
using System.Collections.Generic;
using System.Linq;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Math;
using Xunit;
using Xunit.Sdk;

namespace Enigma.Core.UnitTests.Infrastructure;

/// <summary>
/// The isolation tests all pass by finding nothing, so a walk that looked nowhere would pass too. These show that it
/// finds a leak in every position it covers, and nothing in the members callers cannot see.
/// </summary>
public class BouncyCastleIsolationSelfTests
{
    [Fact]
    public void FindLeaks_ReportsEveryVisiblePosition()
    {
        var prefix = typeof(Leaky).FullName;

        var positions = BouncyCastleIsolation.FindLeaks([typeof(Leaky)])
            .Select(leak => leak[..leak.IndexOf(": ", StringComparison.Ordinal)].Replace(prefix!, "", StringComparison.Ordinal));

        Assert.Equal(
            new[]
            {
                " (base/interface)", ".ctor (parameter)", ".Field (field)", ".get_Property (return)", ".Returned (return)",
                ".ByRef (parameter)", ".Array (parameter)", ".Generic (parameter)", ".Protected (parameter)",
                ".ProtectedInternal (parameter)", ".add_Event (parameter)", ".remove_Event (parameter)",
            }.Order(StringComparer.Ordinal),
            positions.Distinct().Order(StringComparer.Ordinal));
    }

    [Fact]
    public void FindLeaks_IgnoresMembersCallersCannotSee()
        => Assert.Empty(BouncyCastleIsolation.FindLeaks([typeof(Clean)]));

    [Fact]
    public void AssertNoLeak_FailsForALeakAndForNoTypesAtAll()
    {
        Assert.Contains(nameof(BigInteger), Assert.Throws<TrueException>(() => BouncyCastleIsolation.AssertNoLeak([typeof(Leaky)])).Message,
            StringComparison.Ordinal);
        Assert.Throws<NotEmptyException>(() => BouncyCastleIsolation.AssertNoLeak(BouncyCastleIsolation.ExportedTypes("Enigma.Core.Misspelled")));
    }

    // Public so that the walk treats them as exported; the members only need to exist.
    public class Leaky(BigInteger value) : Sha256Digest
    {
        public BigInteger? Field;
        public BigInteger Property => value;
        public BigInteger Returned() => value;
        public void ByRef(ref BigInteger parameter) { }
        public void Array(BigInteger[][] parameter) { }
        public void Generic(Dictionary<string, List<BigInteger>> parameter) { }
        protected void Protected(BigInteger parameter) { }
        protected internal void ProtectedInternal(BigInteger parameter) { }
        public event EventHandler<BigInteger> Event { add { } remove { } }
    }

    public class Clean
    {
        private readonly BigInteger _field = BigInteger.One;
        internal Clean(IDigest digest) { }
        internal BigInteger Internal => _field;
        private protected void PrivateProtected(BigInteger parameter) { }
        public void Visible(byte[] parameter) { }
    }
}
