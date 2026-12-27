using Enigma.Core.Encoding;
using TextEncoding = System.Text.Encoding;

namespace Enigma.Core.Extensions;

/// <summary>
/// Turns Base64, hexadecimal or Base32 text back into bytes, or encodes text as bytes.
/// </summary>
/// <remarks>
/// Text defaults to UTF-8, not to <c>Encoding.Default</c>, which is the system's ANSI code page on .NET Framework: the
/// same call would give different results depending on the runtime.
/// </remarks>
public static class StringExtensions
{
    // TextEncoding aliases System.Text.Encoding: the type name Encoding otherwise collides with the
    // Enigma.Core.Encoding namespace that hosts the Base64/Hex/Base32 services.

    private static readonly Base64Service Base64Service = new();
    private static readonly HexService HexService = new();
    private static readonly Base32Service Base32Service = new();

    /// <summary>
    /// String extensions
    /// </summary>
    /// <param name="str">String</param>
    extension(string str)
    {
        /// <summary>
        /// Decode base64 string to bytes
        /// </summary>
        /// <returns>Bytes</returns>
        public byte[] FromBase64String()
            => Base64Service.Decode(str);

        /// <summary>
        /// Decode hex string to bytes
        /// </summary>
        /// <returns>Bytes</returns>
        public byte[] FromHexString()
            => HexService.Decode(str);

        /// <summary>
        /// Decode base32 string to bytes (RFC 4648; tolerant of case, whitespace and missing padding)
        /// </summary>
        /// <returns>Bytes</returns>
        public byte[] FromBase32String()
            => Base32Service.Decode(str);

        /// <summary>
        /// Encodes all the characters in the specified string into a sequence of bytes
        /// </summary>
        /// <param name="encoding">Encoding. If null, UTF-8 is used (consistent across target frameworks)</param>
        /// <returns>Bytes</returns>
        // ReSharper disable once MemberCanBePrivate.Global
        public byte[] GetBytes(TextEncoding? encoding = null)
            => (encoding ?? TextEncoding.UTF8).GetBytes(str);

        /// <summary>
        /// Encodes all the characters in the specified string into a sequence of bytes with UTF-8 encoding
        /// </summary>
        /// <returns>Bytes</returns>
        public byte[] GetUtf8Bytes()
            => GetBytes(str, TextEncoding.UTF8);

        /// <summary>
        /// Encodes all the characters in the specified string into a sequence of bytes with ASCII encoding
        /// </summary>
        /// <returns>Bytes</returns>
        public byte[] GetAsciiBytes()
            => GetBytes(str, TextEncoding.ASCII);
    }
}
