namespace Enigma.Core.Symmetric.BlockCiphers;

/// <summary>
/// One named method per algorithm, over <see cref="IBlockCipherServiceFactory.Create"/>.
/// </summary>
public static class BlockCipherServiceFactoryExtensions
{
    /// <summary>
    /// BlockCipher service factory extensions
    /// </summary>
    /// <param name="factory">Factory</param>
    extension(IBlockCipherServiceFactory factory)
    {
        /// <summary>Creates a block cipher service for the AES algorithm.</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured block cipher service.</returns>
        public IBlockCipherService CreateAesService(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(BlockCipherAlgorithm.Aes, bufferSize);

        /// <summary>Creates a block cipher service for the DES algorithm.</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured block cipher service.</returns>
        /// <remarks>DES is broken: its 56-bit key can be found by brute force. Provided for legacy interoperability only.</remarks>
        public IBlockCipherService CreateDesService(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(BlockCipherAlgorithm.Des, bufferSize);

        /// <summary>Creates a block cipher service for the Triple DES (3DES / DESede) algorithm.</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured block cipher service.</returns>
        /// <remarks>Triple DES is a legacy cipher whose 64-bit block leaks information once enough data (tens of gigabytes) is encrypted
        /// under one key; provided for legacy interoperability only.</remarks>
        public IBlockCipherService CreateTripleDesService(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(BlockCipherAlgorithm.TripleDes, bufferSize);

        /// <summary>Creates a block cipher service for the Blowfish algorithm.</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured block cipher service.</returns>
        /// <remarks>Blowfish is a legacy cipher whose 64-bit block leaks information once enough data (tens of gigabytes) is encrypted
        /// under one key; provided for legacy interoperability only.</remarks>
        public IBlockCipherService CreateBlowfishService(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(BlockCipherAlgorithm.Blowfish, bufferSize);

        /// <summary>Creates a block cipher service for the Twofish algorithm.</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured block cipher service.</returns>
        public IBlockCipherService CreateTwofishService(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(BlockCipherAlgorithm.Twofish, bufferSize);

        /// <summary>Creates a block cipher service for the Serpent algorithm.</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured block cipher service.</returns>
        public IBlockCipherService CreateSerpentService(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(BlockCipherAlgorithm.Serpent, bufferSize);

        /// <summary>Creates a block cipher service for the Camellia algorithm.</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured block cipher service.</returns>
        public IBlockCipherService CreateCamelliaService(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(BlockCipherAlgorithm.Camellia, bufferSize);

        /// <summary>Creates a block cipher service for the CAST-128 (CAST5) algorithm.</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured block cipher service.</returns>
        /// <remarks>CAST-128 is a legacy cipher whose 64-bit block leaks information once enough data (tens of gigabytes) is encrypted
        /// under one key; provided for legacy interoperability only.</remarks>
        public IBlockCipherService CreateCast128Service(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(BlockCipherAlgorithm.Cast128, bufferSize);

        /// <summary>Creates a block cipher service for the IDEA algorithm.</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured block cipher service.</returns>
        /// <remarks>IDEA is a legacy cipher whose 64-bit block leaks information once enough data (tens of gigabytes) is encrypted
        /// under one key; provided for legacy interoperability only.</remarks>
        public IBlockCipherService CreateIdeaService(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(BlockCipherAlgorithm.Idea, bufferSize);

        /// <summary>Creates a block cipher service for the SEED algorithm.</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured block cipher service.</returns>
        public IBlockCipherService CreateSeedService(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(BlockCipherAlgorithm.Seed, bufferSize);

        /// <summary>Creates a block cipher service for the ARIA algorithm.</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured block cipher service.</returns>
        public IBlockCipherService CreateAriaService(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(BlockCipherAlgorithm.Aria, bufferSize);

        /// <summary>Creates a block cipher service for the SM4 algorithm.</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured block cipher service.</returns>
        public IBlockCipherService CreateSm4Service(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(BlockCipherAlgorithm.Sm4, bufferSize);
    }
}
