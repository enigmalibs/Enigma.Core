namespace Enigma.Core.KeyDerivation;

/// <summary>
/// The hash function backing the HMAC that HKDF (RFC 5869) is built on. It sets the size of the pseudorandom
/// key that extraction returns and the longest key that can be derived: 255 times the output size of the hash.
/// </summary>
public enum HkdfHash
{
    /// <summary>HMAC using SHA-256: a 32-byte pseudorandom key, up to 8160 bytes of output. The recommended default.</summary>
    Sha256,

    /// <summary>HMAC using SHA-384: a 48-byte pseudorandom key, up to 12240 bytes of output.</summary>
    Sha384,

    /// <summary>HMAC using SHA-512: a 64-byte pseudorandom key, up to 16320 bytes of output.</summary>
    Sha512,

    /// <summary>HMAC using SHA-1: a 20-byte pseudorandom key, up to 5100 bytes of output.</summary>
    /// <remarks>Provided for interoperability with existing protocols; prefer <see cref="Sha256"/> for new designs.</remarks>
    Sha1,
}
