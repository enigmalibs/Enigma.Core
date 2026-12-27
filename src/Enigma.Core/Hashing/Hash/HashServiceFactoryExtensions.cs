using System;

namespace Enigma.Core.Hashing.Hash;

/// <summary>
/// One named method per algorithm, over <see cref="IHashServiceFactory.Create"/>.
/// </summary>
public static class HashServiceFactoryExtensions
{
    /// <summary>
    /// Hash service factory extensions
    /// </summary>
    /// <param name="factory">Factory</param>
    extension(IHashServiceFactory factory)
    {
        /// <summary>Creates a hash service for the MD5 algorithm (128-bit digest).</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured hash service.</returns>
        /// <remarks>MD5 is cryptographically broken; provided for legacy interoperability only.</remarks>
        public IHashService CreateMd5Service(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(DigestAlgorithm.Md5, bufferSize);

        /// <summary>Creates a hash service for the SHA-1 algorithm (160-bit digest).</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured hash service.</returns>
        /// <remarks>SHA-1 is deprecated for security-sensitive use; provided for legacy interoperability.</remarks>
        public IHashService CreateSha1Service(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(DigestAlgorithm.Sha1, bufferSize);

        /// <summary>Creates a hash service for the SHA-256 algorithm (256-bit digest).</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured hash service.</returns>
        public IHashService CreateSha256Service(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(DigestAlgorithm.Sha256, bufferSize);

        /// <summary>Creates a hash service for the SHA-512 algorithm (512-bit digest).</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured hash service.</returns>
        public IHashService CreateSha512Service(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(DigestAlgorithm.Sha512, bufferSize);

        /// <summary>Creates a hash service for the SHA-3 algorithm at the requested output size.</summary>
        /// <param name="bitLength">
        /// The digest output size, in bits. One of 224, 256, 384 or 512. Defaults to 256.
        /// </param>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured hash service producing a <paramref name="bitLength"/>/8-byte digest.</returns>
        /// <exception cref="System.ArgumentException">
        /// <paramref name="bitLength"/> is not one of 224, 256, 384 or 512.
        /// </exception>
        public IHashService CreateSha3Service(int bitLength = 256, int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(bitLength switch
            {
                224 => DigestAlgorithm.Sha3_224,
                256 => DigestAlgorithm.Sha3_256,
                384 => DigestAlgorithm.Sha3_384,
                512 => DigestAlgorithm.Sha3_512,
                _ => throw new ArgumentException(
                    "SHA-3 output size must be one of 224, 256, 384 or 512 bits.", nameof(bitLength)),
            }, bufferSize);
    }
}
