using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;

namespace Enigma.Core.Symmetric.BlockCiphers;

/// <summary>
/// Default <see cref="IBlockCipherServiceFactory"/> implementation. Selects the underlying algorithm by
/// binding the matching engine constructor into a <see cref="BlockCipherService"/>; the mode of
/// operation, key, IV/nonce, padding and GCM tag size are supplied per call on the returned service.
/// </summary>
public sealed class BlockCipherServiceFactory : IBlockCipherServiceFactory
{
    /// <inheritdoc />
    public IBlockCipherService Create(BlockCipherAlgorithm algorithm, int bufferSize = CryptoDefaults.StreamBufferSize)
        => new BlockCipherService(EngineFor(algorithm), bufferSize);

    // Chosen here rather than when the service first runs, so that an undefined value fails at creation.
    private static Func<IBlockCipher> EngineFor(BlockCipherAlgorithm algorithm) => algorithm switch
    {
        BlockCipherAlgorithm.Aes => static () => new AesEngine(),
        BlockCipherAlgorithm.Des => static () => new DesEngine(),
        BlockCipherAlgorithm.TripleDes => static () => new DesEdeEngine(), // DESede is Triple DES
        BlockCipherAlgorithm.Blowfish => static () => new BlowfishEngine(),
        BlockCipherAlgorithm.Twofish => static () => new TwofishEngine(),
        BlockCipherAlgorithm.Serpent => static () => new SerpentEngine(),
        BlockCipherAlgorithm.Camellia => static () => new CamelliaEngine(),
        BlockCipherAlgorithm.Cast128 => static () => new Cast5Engine(), // CAST5 is CAST-128
        BlockCipherAlgorithm.Idea => static () => new IdeaEngine(),
        BlockCipherAlgorithm.Seed => static () => new SeedEngine(),
        BlockCipherAlgorithm.Aria => static () => new AriaEngine(),
        BlockCipherAlgorithm.Sm4 => static () => new SM4Engine(),
        _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Unsupported block cipher algorithm."),
    };
}
