using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;

namespace Enigma.Core.Symmetric.BlockCiphers;

/// <summary>
/// Translates the caller's arguments into the BouncyCastle parameters that initialize a cipher. ECB uses a bare
/// <see cref="KeyParameter"/>; CBC and CTR wrap it in <see cref="ParametersWithIV"/>; GCM builds an
/// <see cref="AeadParameters"/> carrying the tag size and (when supplied) the associated data.
/// </summary>
internal static class BlockCipherParametersFactory
{
    /// <summary>Builds the cipher parameters for <paramref name="mode"/>.</summary>
    /// <param name="mode">The block cipher mode of operation.</param>
    /// <param name="key">The secret key.</param>
    /// <param name="iv">The IV/nonce; ignored for ECB, required for CBC/CTR/GCM.</param>
    /// <param name="gcmMacSizeBits">The GCM authentication tag size in bits (used only for GCM).</param>
    /// <param name="associatedData">Optional associated data (used only for GCM).</param>
    internal static ICipherParameters Create(
        BlockCipherMode mode,
        byte[] key,
        byte[]? iv,
        int gcmMacSizeBits,
        byte[]? associatedData)
    {
        switch (mode)
        {
            case BlockCipherMode.Ecb:
                return new KeyParameter(key);

            case BlockCipherMode.Cbc:
            case BlockCipherMode.Ctr:
                return new ParametersWithIV(new KeyParameter(key), iv);

            case BlockCipherMode.Gcm:
                // gcmMacSizeBits is validated by the service before this point, but re-validate here so
                // this method is safe to call directly.
                if (!GcmMacSize.IsValid(gcmMacSizeBits))
                    throw new ArgumentException(GcmMacSize.RangeDescription, nameof(gcmMacSizeBits));

                return associatedData is null
                    ? new AeadParameters(new KeyParameter(key), gcmMacSizeBits, iv)
                    : new AeadParameters(new KeyParameter(key), gcmMacSizeBits, iv, associatedData);

            default:
                throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown block cipher mode.");
        }
    }
}
