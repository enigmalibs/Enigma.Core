using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;

namespace Enigma.Core.Symmetric.StreamCiphers;

/// <summary>
/// Default <see cref="IStreamCipherServiceFactory"/> implementation. Selects the underlying stream
/// cipher by binding the matching BouncyCastle engine (wrapped in a <see cref="BufferedStreamCipher"/>)
/// into a <see cref="StreamCipherService"/>; the key and nonce are supplied per call on the returned
/// service.
/// </summary>
public sealed class StreamCipherServiceFactory : IStreamCipherServiceFactory
{
    /// <inheritdoc />
    public IStreamCipherService Create(StreamCipherAlgorithm algorithm, int bufferSize = CryptoDefaults.StreamBufferSize)
        => new StreamCipherService(CipherFor(algorithm), bufferSize);

    // Chosen here rather than when the service first runs, so that an undefined value fails at creation.
    private static Func<IBufferedCipher> CipherFor(StreamCipherAlgorithm algorithm) => algorithm switch
    {
        StreamCipherAlgorithm.ChaCha7539 => static () => new BufferedStreamCipher(new ChaCha7539Engine()),
        StreamCipherAlgorithm.ChaCha20 => static () => new BufferedStreamCipher(new ChaChaEngine()),
        StreamCipherAlgorithm.Salsa20 => static () => new BufferedStreamCipher(new Salsa20Engine()),
        _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Unsupported stream cipher algorithm."),
    };
}
