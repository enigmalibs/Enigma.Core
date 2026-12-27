namespace Enigma.Core.Symmetric.StreamCiphers;

/// <summary>
/// Factory for creating <see cref="IStreamCipherService"/> instances, one per supported stream cipher.
/// </summary>
public interface IStreamCipherServiceFactory
{
    /// <summary>Creates a stream cipher service for the given algorithm.</summary>
    /// <param name="algorithm">The stream cipher to use.</param>
    /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
    /// <returns>A configured stream cipher service.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="algorithm"/> is not a defined value, or <paramref name="bufferSize"/> is not positive.
    /// </exception>
    IStreamCipherService Create(StreamCipherAlgorithm algorithm, int bufferSize = CryptoDefaults.StreamBufferSize);
}
