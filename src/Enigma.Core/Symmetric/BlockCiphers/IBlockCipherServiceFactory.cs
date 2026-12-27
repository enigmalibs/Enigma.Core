namespace Enigma.Core.Symmetric.BlockCiphers;

/// <summary>
/// Factory for creating <see cref="IBlockCipherService"/> instances, one per block cipher algorithm.
/// The mode of operation, key, IV/nonce and padding are supplied per call on the returned service; the
/// factory selects only the underlying algorithm.
/// </summary>
/// <remarks>
/// Block ciphers encrypt fixed-size blocks of data (typically 64 or 128 bits). The chosen
/// <see cref="BlockCipherMode"/> determines how those blocks are chained and whether an IV/nonce and
/// padding are required.
/// </remarks>
public interface IBlockCipherServiceFactory
{
    /// <summary>Creates a block cipher service for the given algorithm.</summary>
    /// <param name="algorithm">The block cipher to use.</param>
    /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
    /// <returns>A configured block cipher service.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="algorithm"/> is not a defined value, or <paramref name="bufferSize"/> is not positive.
    /// </exception>
    IBlockCipherService Create(BlockCipherAlgorithm algorithm, int bufferSize = CryptoDefaults.StreamBufferSize);
}
