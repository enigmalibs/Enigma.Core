using Org.BouncyCastle.Security;

namespace Enigma.Core.Internal;

/// <summary>
/// The one source of random bytes in the library: keys, salts, IVs, serial numbers and random padding all draw from it.
/// </summary>
/// <remarks>
/// It is seeded from the operating system and safe to share: BouncyCastle's generator locks around every request.
/// There is deliberately no way to replace it, so that a predictable source can never be reached from production code.
/// </remarks>
internal static class SecureRandomProvider
{
    internal static SecureRandom Shared { get; } = new SecureRandom();
}
