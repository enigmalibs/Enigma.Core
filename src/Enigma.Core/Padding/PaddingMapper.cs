using System;
using Enigma.Core.Internal;
using Org.BouncyCastle.Crypto.Paddings;
using Org.BouncyCastle.Security;

namespace Enigma.Core.Padding;

/// <summary>
/// The one translation of <see cref="PaddingScheme"/> into a BouncyCastle padder, shared by
/// <see cref="PaddingService"/> and the block ciphers.
/// </summary>
internal static class PaddingMapper
{
    /// <summary>Creates the padder for <paramref name="scheme"/>, ready for use.</summary>
    /// <param name="scheme">The padding scheme; must not be <see cref="PaddingScheme.None"/>.</param>
    /// <param name="paramName">The name of the caller's parameter the scheme came from, for the exception.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="scheme"/> has no padder.</exception>
    internal static IBlockCipherPadding CreatePadding(PaddingScheme scheme, string paramName)
    {
        switch (scheme)
        {
            case PaddingScheme.Pkcs7:
                return new Pkcs7Padding();

            case PaddingScheme.Iso7816:
                return new ISO7816d4Padding();

            case PaddingScheme.Iso10126:
                // Its filler bytes are random: AddPadding dereferences the source given here.
                var iso10126 = new ISO10126d2Padding();
                iso10126.Init(SecureRandomProvider.Shared);
                return iso10126;

            case PaddingScheme.X923:
                // Deliberately given no random source, which makes it fill with zeros as the scheme specifies.
                return new X923Padding();

            default:
                throw new ArgumentOutOfRangeException(paramName, scheme, "Unsupported padding scheme.");
        }
    }
}
