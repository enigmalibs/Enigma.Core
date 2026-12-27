using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;

namespace Enigma.Core.Symmetric.BlockCiphers;

/// <summary>
/// Creates the raw engine behind each supported algorithm. Internal, so that BouncyCastle's
/// <see cref="IBlockCipher"/> never reaches the public surface; <see cref="BlockCipherServiceFactory"/> binds one of
/// these methods into each service.
/// </summary>
internal static class BlockCipherEngineFactory
{
    internal static IBlockCipher CreateAesEngine() => new AesEngine();
    internal static IBlockCipher CreateDesEngine() => new DesEngine();
    internal static IBlockCipher CreateTripleDesEngine() => new DesEdeEngine(); // DESede is Triple DES
    internal static IBlockCipher CreateBlowfishEngine() => new BlowfishEngine();
    internal static IBlockCipher CreateTwofishEngine() => new TwofishEngine();
    internal static IBlockCipher CreateSerpentEngine() => new SerpentEngine();
    internal static IBlockCipher CreateCamelliaEngine() => new CamelliaEngine();
    internal static IBlockCipher CreateCast128Engine() => new Cast5Engine();    // CAST5 is CAST-128
    internal static IBlockCipher CreateIdeaEngine() => new IdeaEngine();
    internal static IBlockCipher CreateSeedEngine() => new SeedEngine();
    internal static IBlockCipher CreateAriaEngine() => new AriaEngine();
    internal static IBlockCipher CreateSm4Engine() => new SM4Engine();
}
