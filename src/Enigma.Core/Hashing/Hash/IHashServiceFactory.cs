namespace Enigma.Core.Hashing.Hash;

/// <summary>
/// Factory for creating <see cref="IHashService"/> instances, one per supported hash algorithm.
/// </summary>
/// <remarks>
/// A hash service produces a fixed-size digest of arbitrary input. The factory selects only the
/// underlying algorithm; the data to hash is supplied per call on the returned service.
/// </remarks>
public interface IHashServiceFactory
{
    /// <summary>Creates a hash service for the given algorithm.</summary>
    /// <param name="algorithm">The hash algorithm to use.</param>
    /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
    /// <returns>A configured hash service.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="algorithm"/> is not a defined value, or <paramref name="bufferSize"/> is not positive.
    /// </exception>
    IHashService Create(DigestAlgorithm algorithm, int bufferSize = CryptoDefaults.StreamBufferSize);
}
