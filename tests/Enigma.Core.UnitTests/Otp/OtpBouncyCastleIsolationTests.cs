using Enigma.Core.Otp;
using Enigma.Core.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Core.UnitTests.Otp;

/// <summary>
/// Principle 1, scoped to the OTP surface: <see cref="HotpService"/> composes over Core's
/// <see cref="Enigma.Core.Hashing.Hmac.IHmacService"/> and uses BouncyCastle's
/// <c>Arrays.FixedTimeEquals</c> for constant-time code comparison internally, so this guard proves the
/// backend never leaks. It walks every exported type in the <c>Enigma.Core.Otp</c> namespace and fails
/// if any <c>Org.BouncyCastle.*</c> type appears on a base type, implemented interface, exposed method
/// return/parameter, constructor parameter, or exposed field. (The assembly-wide
/// <c>BouncyCastleIsolationTests</c> covers the same property for the whole surface; this ties the
/// guarantee to the OTP acceptance criterion.)
/// </summary>
public class OtpBouncyCastleIsolationTests
{
    private const string OtpNamespace = "Enigma.Core.Otp";

    [Fact]
    public void NoOtpType_ExposesBouncyCastleType()
    {
        var otpTypes = BouncyCastleIsolation.ExportedTypes(OtpNamespace);

        // Sanity: the reflection scope actually found the OTP surface.
        Assert.Contains(typeof(HotpService), otpTypes);
        Assert.Contains(typeof(HotpServiceFactory), otpTypes);
        Assert.Contains(typeof(TotpService), otpTypes);
        Assert.Contains(typeof(TotpServiceFactory), otpTypes);

        BouncyCastleIsolation.AssertNoLeak(otpTypes);
    }
}
