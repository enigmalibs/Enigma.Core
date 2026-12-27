namespace Enigma.Core.Checksum;

/// <summary>
/// Factory for creating <see cref="IChecksumService"/> instances, one per supported CRC variant.
/// </summary>
/// <remarks>
/// The factory selects only the variant; the data to checksum is supplied per call on the returned
/// service. See <see cref="IChecksumService"/> for why a CRC is never a substitute for a
/// cryptographic integrity check.
/// </remarks>
public interface IChecksumServiceFactory
{
    /// <summary>Creates a checksum service for the given algorithm.</summary>
    /// <param name="algorithm">The CRC variant to use.</param>
    /// <param name="bufferSize">Size of the internal stream-read buffer, in bytes. Defaults to 4096.</param>
    /// <returns>A configured checksum service.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="algorithm"/> is not a defined value, or <paramref name="bufferSize"/> is not positive.
    /// </exception>
    IChecksumService Create(ChecksumAlgorithm algorithm, int bufferSize = CryptoDefaults.StreamBufferSize);
}
