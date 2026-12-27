namespace Enigma.Core.Hashing.Hmac;

/// <summary>
/// Factory for creating <see cref="IHmacService"/> instances, one per supported HMAC algorithm.
/// </summary>
/// <remarks>
/// The factory selects the underlying hash algorithm that backs the HMAC construction; the data and
/// secret key are supplied per call on the returned service.
/// </remarks>
public interface IHmacServiceFactory
{
    /// <summary>Creates an HMAC service for the given algorithm.</summary>
    /// <param name="algorithm">The hash algorithm that backs the HMAC.</param>
    /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
    /// <returns>A configured HMAC service.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="algorithm"/> is not a defined value, or <paramref name="bufferSize"/> is not positive.
    /// </exception>
    IHmacService Create(HmacAlgorithm algorithm, int bufferSize = CryptoDefaults.StreamBufferSize);
}
