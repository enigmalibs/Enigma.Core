namespace Enigma.Core.Hashing.Hmac;

/// <summary>
/// Hash algorithms that can back the HMAC of an <see cref="IHmacServiceFactory"/>.
/// </summary>
public enum HmacAlgorithm
{
    /// <summary>HMAC-SHA256.</summary>
    Sha256,

    /// <summary>HMAC-SHA512.</summary>
    Sha512,

    /// <summary>HMAC-SHA1. SHA-1 is deprecated for security-sensitive use; legacy interoperability only.</summary>
    Sha1,
}
