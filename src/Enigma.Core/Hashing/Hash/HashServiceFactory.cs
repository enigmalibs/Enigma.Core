using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;

namespace Enigma.Core.Hashing.Hash;

/// <summary>
/// Default <see cref="IHashServiceFactory"/> implementation. Selects the underlying digest algorithm
/// and hands a configured <see cref="HashService"/> back as an <see cref="IHashService"/>.
/// </summary>
public sealed class HashServiceFactory : IHashServiceFactory
{
    /// <inheritdoc />
    public IHashService Create(DigestAlgorithm algorithm, int bufferSize = CryptoDefaults.StreamBufferSize)
        => new HashService(DigestFor(algorithm), bufferSize);

    // Chosen here rather than when the service first runs, so that an undefined value fails at creation.
    private static Func<IDigest> DigestFor(DigestAlgorithm algorithm) => algorithm switch
    {
        DigestAlgorithm.Sha256 => static () => new Sha256Digest(),
        DigestAlgorithm.Sha512 => static () => new Sha512Digest(),
        DigestAlgorithm.Sha3_224 => static () => new Sha3Digest(224),
        DigestAlgorithm.Sha3_256 => static () => new Sha3Digest(256),
        DigestAlgorithm.Sha3_384 => static () => new Sha3Digest(384),
        DigestAlgorithm.Sha3_512 => static () => new Sha3Digest(512),
        DigestAlgorithm.Sha1 => static () => new Sha1Digest(),
        DigestAlgorithm.Md5 => static () => new MD5Digest(),
        _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Unsupported hash algorithm."),
    };
}
