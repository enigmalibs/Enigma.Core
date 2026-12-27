using Enigma.Core.Encoding;
using TextEncoding = System.Text.Encoding;

namespace Enigma.Core.Extensions;

/// <summary>
/// Turns bytes into Base64, hexadecimal or Base32 text, or decodes them as text.
/// </summary>
/// <remarks>
/// Text defaults to UTF-8, not to <c>Encoding.Default</c>, which is the system's ANSI code page on .NET Framework: the
/// same call would give different results depending on the runtime.
/// </remarks>
public static class ByteArrayExtensions
{
    // TextEncoding aliases System.Text.Encoding: the type name Encoding otherwise collides with the
    // Enigma.Core.Encoding namespace that hosts the Base64/Hex/Base32 services.

    private static readonly Base64Service Base64Service = new();
    private static readonly HexService HexService = new();
    private static readonly Base32Service Base32Service = new();

    /// <summary>
    /// Bytes extensions (byte[])
    /// </summary>
    /// <param name="bytes">Bytes</param>
    extension(byte[] bytes)
    {
        /// <summary>
        /// Encode bytes to base64 string
        /// </summary>
        /// <returns>Base64 string</returns>
        public string ToBase64String()
            => Base64Service.Encode(bytes);

        /// <summary>
        /// Encode bytes to hex string
        /// </summary>
        /// <returns>Hex string</returns>
        public string ToHexString()
            => HexService.Encode(bytes);

        /// <summary>
        /// Encode bytes to base32 string (RFC 4648, padded)
        /// </summary>
        /// <returns>Base32 string</returns>
        public string ToBase32String()
            => Base32Service.Encode(bytes);

        /// <summary>
        /// Decodes all the bytes in the specified byte array into a string
        /// </summary>
        /// <param name="encoding">Encoding. If null, UTF-8 is used (consistent across target frameworks)</param>
        /// <returns>String</returns>
        // ReSharper disable once MemberCanBePrivate.Global
        public string GetString(TextEncoding? encoding = null)
            => (encoding ?? TextEncoding.UTF8).GetString(bytes);

        /// <summary>
        /// Decodes all the bytes in the specified byte array into a string with UTF-8 encoding
        /// </summary>
        /// <returns>String</returns>
        public string GetUtf8String()
            => GetString(bytes, TextEncoding.UTF8);

        /// <summary>
        /// Decodes all the bytes in the specified byte array into a string with ASCII encoding
        /// </summary>
        /// <returns>String</returns>
        public string GetAsciiString()
            => GetString(bytes, TextEncoding.ASCII);
    }
}
