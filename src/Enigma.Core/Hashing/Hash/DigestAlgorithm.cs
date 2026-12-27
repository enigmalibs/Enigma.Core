namespace Enigma.Core.Hashing.Hash;

/// <summary>
/// Hash algorithms supported by <see cref="IHashServiceFactory"/>.
/// </summary>
public enum DigestAlgorithm
{
    /// <summary>SHA-256 (256-bit digest).</summary>
    Sha256,

    /// <summary>SHA-512 (512-bit digest).</summary>
    Sha512,

    /// <summary>SHA-3 with a 224-bit digest.</summary>
    Sha3_224,

    /// <summary>SHA-3 with a 256-bit digest.</summary>
    Sha3_256,

    /// <summary>SHA-3 with a 384-bit digest.</summary>
    Sha3_384,

    /// <summary>SHA-3 with a 512-bit digest.</summary>
    Sha3_512,

    /// <summary>SHA-1 (160-bit digest). Deprecated for security-sensitive use; legacy interoperability only.</summary>
    Sha1,

    /// <summary>MD5 (128-bit digest). Cryptographically broken; legacy interoperability only.</summary>
    Md5,
}
