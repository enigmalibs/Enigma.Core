namespace Enigma.Core.Symmetric.StreamCiphers;

/// <summary>
/// Stream cipher algorithms supported by <see cref="IStreamCipherServiceFactory"/>.
/// </summary>
public enum StreamCipherAlgorithm
{
    /// <summary>ChaCha20 as specified by RFC 7539: 96-bit nonce, 32-bit counter. The choice for new work.</summary>
    ChaCha7539,

    /// <summary>The original ChaCha20: 64-bit nonce, 64-bit counter.</summary>
    ChaCha20,

    /// <summary>Salsa20, the predecessor of ChaCha20.</summary>
    Salsa20,
}
