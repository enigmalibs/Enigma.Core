using System;
using System.IO;
using Org.BouncyCastle.Utilities.Encoders;

namespace Enigma.Core.Encoding;

/// <summary>
/// Encodes and decodes binary data using hexadecimal (base-16) text.
/// </summary>
/// <remarks>
/// <see cref="Encode"/> emits <b>lowercase</b> hexadecimal; <see cref="Decode"/> accepts either case.
/// </remarks>
public sealed class HexService : IEncodingService
{
    /// <inheritdoc />
    public string Encode(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        return Hex.ToHexString(data);
    }

    /// <inheritdoc />
    public byte[] Decode(string encoded)
    {
        if (encoded is null) throw new ArgumentNullException(nameof(encoded));
        try
        {
            return Hex.Decode(encoded);
        }
        // BouncyCastle reports a character outside the hexadecimal alphabet as IOException, and an odd number of
        // digits or a non-ASCII character by running off the end of an array.
        catch (Exception ex) when (ex is IOException or IndexOutOfRangeException)
        {
            throw new FormatException("The text is not valid hexadecimal.", ex);
        }
    }
}
