namespace Enigma.Core.KeyDerivation;

/// <summary>
/// Derives cryptographic keys from secret key material with HKDF, the HMAC-based extract-and-expand key
/// derivation function of RFC 5869. Extraction concentrates the entropy of the input into a fixed-size
/// pseudorandom key; expansion stretches that key into the requested number of bytes, bound to a label.
/// </summary>
/// <remarks>
/// HKDF is for input that is already hard to guess: a shared secret from a key exchange, a random master key,
/// or the output of a password function. It has no work factor, so it must not be applied to a password
/// directly: stretch the password with <see cref="IArgon2Service"/> or <see cref="IPbkdf2Service"/> first.
/// </remarks>
public interface IHkdfService
{
    /// <summary>
    /// Derives a key of the requested length from input key material: extraction followed by expansion
    /// (RFC 5869 section 2).
    /// </summary>
    /// <param name="inputKeyMaterial">The secret to derive from. It may be empty.</param>
    /// <param name="salt">
    /// An optional value, which need not be secret, that makes the extraction independent of other uses of the
    /// same input. <see langword="null"/> or an empty array selects the default of RFC 5869: as many zero bytes
    /// as the hash outputs.
    /// </param>
    /// <param name="info">
    /// An optional label that binds the derived key to its purpose. Different labels give unrelated keys from
    /// the same input. <see langword="null"/> is the same as an empty label.
    /// </param>
    /// <param name="keySizeBytes">
    /// The desired length of the derived key, in bytes: from 1 to 255 times the output size of the hash.
    /// </param>
    /// <param name="hash">The hash backing the HMAC. Defaults to <see cref="HkdfHash.Sha256"/>.</param>
    /// <returns>The derived key, <paramref name="keySizeBytes"/> bytes long.</returns>
    /// <remarks>
    /// The result equals <see cref="Expand"/> applied to the result of <see cref="Extract"/>. Give each key its
    /// own <paramref name="info"/>: with the same inputs, a shorter key is the beginning of a longer one. The
    /// arrays are used as-is: they are neither modified nor cleared, so the caller owns their lifetime, and that
    /// of the returned key.
    /// </remarks>
    /// <exception cref="System.ArgumentNullException"><paramref name="inputKeyMaterial"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="keySizeBytes"/> is not between 1 and 255 times the output size of the hash, or
    /// <paramref name="hash"/> is not a defined value.
    /// </exception>
    byte[] DeriveKey(
        byte[] inputKeyMaterial,
        byte[]? salt,
        byte[]? info,
        int keySizeBytes,
        HkdfHash hash = HkdfHash.Sha256);

    /// <summary>
    /// Extracts a pseudorandom key from input key material: the first step of HKDF (RFC 5869 section 2.2).
    /// </summary>
    /// <param name="inputKeyMaterial">The secret to extract from. It may be empty.</param>
    /// <param name="salt">
    /// An optional value, which need not be secret, that makes the extraction independent of other uses of the
    /// same input. <see langword="null"/> or an empty array selects the default of RFC 5869: as many zero bytes
    /// as the hash outputs.
    /// </param>
    /// <param name="hash">The hash backing the HMAC. Defaults to <see cref="HkdfHash.Sha256"/>.</param>
    /// <returns>The pseudorandom key, as long as the output of the hash.</returns>
    /// <remarks>
    /// The pseudorandom key is a secret: it is the input of <see cref="Expand"/>, not a key to encrypt with.
    /// The arrays are used as-is: they are neither modified nor cleared.
    /// </remarks>
    /// <exception cref="System.ArgumentNullException"><paramref name="inputKeyMaterial"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="hash"/> is not a defined value.</exception>
    byte[] Extract(
        byte[] inputKeyMaterial,
        byte[]? salt,
        HkdfHash hash = HkdfHash.Sha256);

    /// <summary>
    /// Expands a pseudorandom key into a key of the requested length: the second step of HKDF (RFC 5869
    /// section 2.3). Call it once per label to derive several keys from one pseudorandom key.
    /// </summary>
    /// <param name="pseudorandomKey">
    /// A uniformly random secret at least as long as the output of the hash: the result of <see cref="Extract"/>,
    /// or a random key.
    /// </param>
    /// <param name="info">
    /// An optional label that binds the derived key to its purpose. Different labels give unrelated keys from
    /// the same pseudorandom key. <see langword="null"/> is the same as an empty label.
    /// </param>
    /// <param name="keySizeBytes">
    /// The desired length of the derived key, in bytes: from 1 to 255 times the output size of the hash.
    /// </param>
    /// <param name="hash">
    /// The hash backing the HMAC; the one <see cref="Extract"/> was called with. Defaults to
    /// <see cref="HkdfHash.Sha256"/>.
    /// </param>
    /// <returns>The derived key, <paramref name="keySizeBytes"/> bytes long.</returns>
    /// <remarks>
    /// Expansion alone does not make a weak input uniform: pass input that is not uniformly random, such as a
    /// Diffie-Hellman shared secret, through <see cref="Extract"/> or <see cref="DeriveKey"/> instead. The
    /// arrays are used as-is: they are neither modified nor cleared.
    /// </remarks>
    /// <exception cref="System.ArgumentNullException"><paramref name="pseudorandomKey"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">
    /// <paramref name="pseudorandomKey"/> is shorter than the output of the hash.
    /// </exception>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="keySizeBytes"/> is not between 1 and 255 times the output size of the hash, or
    /// <paramref name="hash"/> is not a defined value.
    /// </exception>
    byte[] Expand(
        byte[] pseudorandomKey,
        byte[]? info,
        int keySizeBytes,
        HkdfHash hash = HkdfHash.Sha256);
}
