using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;

namespace Enigma.Core.Hashing.Hmac;

/// <summary>
/// Default <see cref="IHmacServiceFactory"/> implementation. Selects the underlying digest that backs
/// the HMAC construction and hands a configured <see cref="HmacService"/> back as an
/// <see cref="IHmacService"/>. The secret key is supplied per call on the returned service.
/// </summary>
public sealed class HmacServiceFactory : IHmacServiceFactory
{
    /// <inheritdoc />
    public IHmacService Create(HmacAlgorithm algorithm, int bufferSize = CryptoDefaults.StreamBufferSize)
        => new HmacService(DigestFor(algorithm), bufferSize);

    // Chosen here rather than when the service first runs, so that an undefined value fails at creation.
    private static Func<IDigest> DigestFor(HmacAlgorithm algorithm) => algorithm switch
    {
        HmacAlgorithm.Sha256 => static () => new Sha256Digest(),
        HmacAlgorithm.Sha512 => static () => new Sha512Digest(),
        HmacAlgorithm.Sha1 => static () => new Sha1Digest(),
        _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Unsupported HMAC algorithm."),
    };
}
