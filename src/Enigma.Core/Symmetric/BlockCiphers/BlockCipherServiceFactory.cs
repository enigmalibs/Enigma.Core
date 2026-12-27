namespace Enigma.Core.Symmetric.BlockCiphers;

/// <summary>
/// Default <see cref="IBlockCipherServiceFactory"/> implementation. Selects the underlying algorithm by
/// binding the matching engine constructor into a <see cref="BlockCipherService"/>; the mode of
/// operation, key, IV/nonce, padding and GCM tag size are supplied per call on the returned service.
/// </summary>
public sealed class BlockCipherServiceFactory : IBlockCipherServiceFactory
{
    /// <inheritdoc />
    public IBlockCipherService CreateAesService(int bufferSize = CryptoDefaults.StreamBufferSize)
        => new BlockCipherService(BlockCipherEngineFactory.CreateAesEngine, bufferSize);

    /// <inheritdoc />
    public IBlockCipherService CreateDesService(int bufferSize = CryptoDefaults.StreamBufferSize)
        => new BlockCipherService(BlockCipherEngineFactory.CreateDesEngine, bufferSize);

    /// <inheritdoc />
    public IBlockCipherService CreateTripleDesService(int bufferSize = CryptoDefaults.StreamBufferSize)
        => new BlockCipherService(BlockCipherEngineFactory.CreateTripleDesEngine, bufferSize);

    /// <inheritdoc />
    public IBlockCipherService CreateBlowfishService(int bufferSize = CryptoDefaults.StreamBufferSize)
        => new BlockCipherService(BlockCipherEngineFactory.CreateBlowfishEngine, bufferSize);

    /// <inheritdoc />
    public IBlockCipherService CreateTwofishService(int bufferSize = CryptoDefaults.StreamBufferSize)
        => new BlockCipherService(BlockCipherEngineFactory.CreateTwofishEngine, bufferSize);

    /// <inheritdoc />
    public IBlockCipherService CreateSerpentService(int bufferSize = CryptoDefaults.StreamBufferSize)
        => new BlockCipherService(BlockCipherEngineFactory.CreateSerpentEngine, bufferSize);

    /// <inheritdoc />
    public IBlockCipherService CreateCamelliaService(int bufferSize = CryptoDefaults.StreamBufferSize)
        => new BlockCipherService(BlockCipherEngineFactory.CreateCamelliaEngine, bufferSize);

    /// <inheritdoc />
    public IBlockCipherService CreateCast128Service(int bufferSize = CryptoDefaults.StreamBufferSize)
        => new BlockCipherService(BlockCipherEngineFactory.CreateCast128Engine, bufferSize);

    /// <inheritdoc />
    public IBlockCipherService CreateIdeaService(int bufferSize = CryptoDefaults.StreamBufferSize)
        => new BlockCipherService(BlockCipherEngineFactory.CreateIdeaEngine, bufferSize);

    /// <inheritdoc />
    public IBlockCipherService CreateSeedService(int bufferSize = CryptoDefaults.StreamBufferSize)
        => new BlockCipherService(BlockCipherEngineFactory.CreateSeedEngine, bufferSize);

    /// <inheritdoc />
    public IBlockCipherService CreateAriaService(int bufferSize = CryptoDefaults.StreamBufferSize)
        => new BlockCipherService(BlockCipherEngineFactory.CreateAriaEngine, bufferSize);

    /// <inheritdoc />
    public IBlockCipherService CreateSm4Service(int bufferSize = CryptoDefaults.StreamBufferSize)
        => new BlockCipherService(BlockCipherEngineFactory.CreateSm4Engine, bufferSize);
}
