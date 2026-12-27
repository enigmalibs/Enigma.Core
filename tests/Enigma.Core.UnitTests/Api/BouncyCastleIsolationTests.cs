using Enigma.Core.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Core.UnitTests.Api;

/// <summary>
/// Principle 1 — no BouncyCastle type may appear on the public surface of <c>Enigma.Core</c>. Now
/// that the library references <c>BouncyCastle.Cryptography</c>, this reflection guard is the
/// load-bearing guarantee for every downstream restoration: it walks every exported type and its
/// public/protected members and fails if any return type, parameter type, field/property/event type,
/// base type, implemented interface, or generic type argument lives in an <c>Org.BouncyCastle.*</c>
/// namespace. (Property and event types are covered transitively through their accessor methods.)
/// </summary>
public class BouncyCastleIsolationTests
{
    [Fact]
    public void NoExportedMember_ExposesBouncyCastleType()
        => BouncyCastleIsolation.AssertNoLeak(BouncyCastleIsolation.ExportedTypes());
}
