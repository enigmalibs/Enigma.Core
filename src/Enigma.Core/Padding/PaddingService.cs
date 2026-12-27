using System;
using System.Security.Cryptography;
using Org.BouncyCastle.Crypto;

namespace Enigma.Core.Padding;

/// <summary>
/// Provides padding and unpadding functionality for block cipher operations, following a configured
/// <see cref="PaddingScheme"/>.
/// </summary>
/// <remarks>
/// Instances are created by <see cref="PaddingServiceFactory"/> only; the scheme is chosen there. The
/// underlying padding implementation is wired internally, so no BouncyCastle type appears on the
/// public surface.
/// </remarks>
public sealed class PaddingService : IPaddingService
{
    private const string CorruptPaddingMessage = "The padding is corrupt or was applied with a different scheme.";

    private readonly PaddingScheme _scheme;

    // Internal so only the factory (same assembly) can construct a service; the PaddingScheme -> BC
    // padding mapping (and any BouncyCastle type it touches) never becomes part of the public API
    // surface (principle 1 — BouncyCastle stays hidden).
    internal PaddingService(PaddingScheme scheme)
    {
        // Created once here only to reject an unsupported scheme at construction rather than at the first use.
        _ = PaddingMapper.CreatePadding(scheme, nameof(scheme));
        _scheme = scheme;
    }

    /// <inheritdoc />
    public byte[] Pad(byte[] data, int blockSize)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (blockSize is < 1 or > byte.MaxValue)
            throw new ArgumentException($"Invalid block size {blockSize}", nameof(blockSize));

        var paddingLength = blockSize - data.Length % blockSize;
        var paddedData = new byte[data.Length + paddingLength];
        Array.Copy(data, 0, paddedData, 0, data.Length);

        var padder = PaddingMapper.CreatePadding(_scheme, nameof(_scheme));
        padder.AddPadding(paddedData, data.Length);

        return paddedData;
    }

    /// <inheritdoc />
    public byte[] Unpad(byte[] data, int blockSize)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (blockSize is < 1 or > byte.MaxValue)
            throw new ArgumentException($"Invalid block size {blockSize}", nameof(blockSize));
        if (data.Length % blockSize != 0 || data.Length < blockSize)
            throw new ArgumentException($"Invalid padded data length {data.Length}", nameof(data));

        var paddingLength = CountPadding(data, blockSize);

        var unpaddedData = new byte[data.Length - paddingLength];
        Array.Copy(data, 0, unpaddedData, 0, data.Length - paddingLength);

        return unpaddedData;
    }

    // Reads the padding length off the last block. BouncyCastle only checks it against the whole array, so a count
    // larger than one block, which no scheme can produce, is rejected here.
    private int CountPadding(byte[] data, int blockSize)
    {
        int paddingLength;
        try
        {
            paddingLength = PaddingMapper.CreatePadding(_scheme, nameof(_scheme)).PadCount(data);
        }
        catch (InvalidCipherTextException ex)
        {
            throw new CryptographicException(CorruptPaddingMessage, ex);
        }

        return paddingLength <= blockSize
            ? paddingLength
            : throw new CryptographicException(CorruptPaddingMessage);
    }
}
