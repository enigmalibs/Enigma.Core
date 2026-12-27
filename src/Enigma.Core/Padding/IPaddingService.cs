using System;
using System.Security.Cryptography;

namespace Enigma.Core.Padding;

/// <summary>
/// Defines operations for applying and removing padding to data blocks for cryptographic operations.
/// Padding ensures data blocks meet the required size for block ciphers and similar algorithms.
/// </summary>
public interface IPaddingService
{
    /// <summary>
    /// Applies padding to the input data to ensure it matches the specified block size.
    /// </summary>
    /// <param name="data">The original data bytes to be padded.</param>
    /// <param name="blockSize">The required block size in bytes (must be positive).</param>
    /// <returns>A new byte array containing the original data with appropriate padding.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="data"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="blockSize"/> is not between 1 and 255.</exception>
    byte[] Pad(byte[] data, int blockSize);

    /// <summary>
    /// Removes padding from previously padded data.
    /// </summary>
    /// <param name="data">The padded data bytes to be processed.</param>
    /// <param name="blockSize">The block size in bytes used during padding.</param>
    /// <returns>A new byte array with padding removed, containing only the original data.</returns>
    /// <remarks>
    /// Not every corruption can be detected: ISO 10126-2 and ANSI X9.23 only record the padding length, so any
    /// plausible last byte is accepted. Use an authenticated mode when tampering has to be detected.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="data"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="blockSize"/> is not between 1 and 255, or the length of <paramref name="data"/> is not a
    /// positive multiple of it.
    /// </exception>
    /// <exception cref="CryptographicException">The padding is corrupt.</exception>
    byte[] Unpad(byte[] data, int blockSize);
}
