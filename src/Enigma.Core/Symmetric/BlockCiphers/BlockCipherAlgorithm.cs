namespace Enigma.Core.Symmetric.BlockCiphers;

/// <summary>
/// Block cipher algorithms supported by <see cref="IBlockCipherServiceFactory"/>.
/// </summary>
public enum BlockCipherAlgorithm
{
    /// <summary>AES. The choice for new work.</summary>
    Aes,

    /// <summary>DES. Broken: its 56-bit key can be found by brute force. Legacy interoperability only.</summary>
    Des,

    /// <summary>Triple DES (3DES / DESede). Legacy: its 64-bit block leaks information once enough data is encrypted under one key.</summary>
    TripleDes,

    /// <summary>Blowfish. Legacy: its 64-bit block leaks information once enough data is encrypted under one key.</summary>
    Blowfish,

    /// <summary>Twofish.</summary>
    Twofish,

    /// <summary>Serpent.</summary>
    Serpent,

    /// <summary>Camellia.</summary>
    Camellia,

    /// <summary>CAST-128 (CAST5). Legacy: its 64-bit block leaks information once enough data is encrypted under one key.</summary>
    Cast128,

    /// <summary>IDEA. Legacy: its 64-bit block leaks information once enough data is encrypted under one key.</summary>
    Idea,

    /// <summary>SEED.</summary>
    Seed,

    /// <summary>ARIA.</summary>
    Aria,

    /// <summary>SM4.</summary>
    Sm4,
}
