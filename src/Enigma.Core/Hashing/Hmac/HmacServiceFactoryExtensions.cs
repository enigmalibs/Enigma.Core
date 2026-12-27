namespace Enigma.Core.Hashing.Hmac;

/// <summary>
/// One named method per algorithm, over <see cref="IHmacServiceFactory.Create"/>.
/// </summary>
public static class HmacServiceFactoryExtensions
{
    /// <summary>
    /// Hmac service factory extensions
    /// </summary>
    /// <param name="factory">Factory</param>
    extension(IHmacServiceFactory factory)
    {
        /// <summary>Creates an HMAC service backed by SHA-1 (HMAC-SHA1).</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured HMAC service.</returns>
        /// <remarks>SHA-1 is deprecated for security-sensitive use; provided for legacy interoperability.</remarks>
        public IHmacService CreateHmacSha1Service(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(HmacAlgorithm.Sha1, bufferSize);

        /// <summary>Creates an HMAC service backed by SHA-256 (HMAC-SHA256).</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured HMAC service.</returns>
        public IHmacService CreateHmacSha256Service(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(HmacAlgorithm.Sha256, bufferSize);

        /// <summary>Creates an HMAC service backed by SHA-512 (HMAC-SHA512).</summary>
        /// <param name="bufferSize">Size of the internal processing buffer, in bytes. Defaults to 4096.</param>
        /// <returns>A configured HMAC service.</returns>
        public IHmacService CreateHmacSha512Service(int bufferSize = CryptoDefaults.StreamBufferSize)
            => factory.Create(HmacAlgorithm.Sha512, bufferSize);
    }
}
