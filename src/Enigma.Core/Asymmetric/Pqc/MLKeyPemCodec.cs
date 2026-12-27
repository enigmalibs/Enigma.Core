using System;
using Enigma.Core.Internal;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Pkcs;

namespace Enigma.Core.Asymmetric.Pqc;

/// <summary>
/// The PEM reading and writing that ML-DSA and ML-KEM keys have in common. A family derives from it to supply its
/// BouncyCastle types, which share no useful base of their own.
/// </summary>
/// <typeparam name="TParameterSet">The library's parameter-set enum.</typeparam>
/// <typeparam name="TParameters">BouncyCastle's parameter object.</typeparam>
/// <typeparam name="TPublicKey">BouncyCastle's public key.</typeparam>
/// <typeparam name="TPrivateKey">BouncyCastle's private key.</typeparam>
/// <typeparam name="TFormat">BouncyCastle's private-key encoding preference, a distinct type in each family.</typeparam>
internal abstract class MLKeyPemCodec<TParameterSet, TParameters, TPublicKey, TPrivateKey, TFormat>
    where TParameterSet : struct, Enum
    where TPublicKey : AsymmetricKeyParameter
    where TPrivateKey : AsymmetricKeyParameter
{
    /// <summary>The family's name as it appears in messages, for example <c>ML-DSA</c>.</summary>
    protected abstract string Family { get; }

    protected abstract TFormat SeedOnly { get; }
    protected abstract TFormat EncodingOnly { get; }
    protected abstract TFormat SeedAndEncoding { get; }

    protected abstract TParameters ToParameters(TParameterSet parameterSet);
    protected abstract AsymmetricCipherKeyPair GenerateKeyPair(TParameters parameters);
    protected abstract TPrivateKey WithPreferredFormat(TPrivateKey key, TFormat format);
    protected abstract TPublicKey DecodePublicKey(TParameters parameters, byte[] encoding);
    protected abstract TPrivateKey DecodePrivateKey(TParameters parameters, byte[] encoding);
    protected abstract (byte[] Encoding, TParameterSet ParameterSet) EncodePublicKey(TPublicKey key, string paramName);
    protected abstract (byte[] Encoding, TParameterSet ParameterSet) EncodePrivateKey(TPrivateKey key, string paramName);

    internal (string PublicKeyPem, string PrivateKeyPem) GenerateKeyPairPem(
        TParameterSet parameterSet, char[]? password, MLPrivateKeyPemFormat format)
    {
        var parameters = ToParameters(parameterSet);
        var preferredFormat = ToBcFormat(format);

        var pair = GenerateKeyPair(parameters);

        // The format has to be pinned on the freshly generated key, while its seed is still available: an
        // expanded key rebuilt from an encoding has no seed and rejects the two seed-bearing formats.
        var privateKey = WithPreferredFormat((TPrivateKey)pair.Private, preferredFormat);
        var keyInfo = PrivateKeyInfoFactory.CreatePrivateKeyInfo(privateKey);

        return (PemEnvelope.WritePublicKeyPem(pair.Public), PemEnvelope.WritePrivateKeyPem(keyInfo, password));
    }

    internal string ToPublicKeyPem(byte[] publicKey, TParameterSet parameterSet)
    {
        if (publicKey is null) throw new ArgumentNullException(nameof(publicKey));

        // Mapped before the try: an undefined enum value must stay an ArgumentOutOfRangeException rather than be
        // re-wrapped as a malformed-key ArgumentException (it derives from ArgumentException).
        var parameters = ToParameters(parameterSet);

        TPublicKey key;
        try
        {
            key = DecodePublicKey(parameters, publicKey);
        }
        catch (Exception ex) when (IsKeyInputFailure(ex))
        {
            throw new ArgumentException(
                $"The bytes are not a valid {Family} public key for {parameterSet}.", nameof(publicKey), ex);
        }

        return PemEnvelope.WritePublicKeyPem(key);
    }

    internal string ToPrivateKeyPem(byte[] privateKey, TParameterSet parameterSet, char[]? password)
    {
        if (privateKey is null) throw new ArgumentNullException(nameof(privateKey));

        var parameters = ToParameters(parameterSet);

        TPrivateKey key;
        try
        {
            // EncodingOnly is pinned explicitly. A key rebuilt from an encoding already defaults to it, but saying
            // so keeps the intent visible and immune to an upstream default change — and it is the only format a
            // seedless key can produce.
            key = WithPreferredFormat(DecodePrivateKey(parameters, privateKey), EncodingOnly);
        }
        catch (Exception ex) when (IsKeyInputFailure(ex))
        {
            throw new ArgumentException(
                $"The bytes are not a valid {Family} private key for {parameterSet}.", nameof(privateKey), ex);
        }

        return PemEnvelope.WritePrivateKeyPem(PrivateKeyInfoFactory.CreatePrivateKeyInfo(key), password);
    }

    internal (byte[] PublicKey, TParameterSet ParameterSet) FromPublicKeyPem(string pem)
    {
        if (pem is null) throw new ArgumentNullException(nameof(pem));

        return PemEnvelope.ReadPublicKey(pem, nameof(pem)) is TPublicKey key
            ? EncodePublicKey(key, nameof(pem))
            : throw new ArgumentException($"The PEM does not contain an {Family} public key.", nameof(pem));
    }

    // The encoding is the expanded FIPS key whatever format the PEM stored: a seed-only key is expanded on the way
    // out, so the caller always receives bytes that the family's own service accepts.
    internal (byte[] PrivateKey, TParameterSet ParameterSet) FromPrivateKeyPem(string pem, char[]? password)
    {
        if (pem is null) throw new ArgumentNullException(nameof(pem));

        return PemEnvelope.ReadPrivateKey(pem, password, nameof(pem)) is TPrivateKey key
            ? EncodePrivateKey(key, nameof(pem))
            : throw new ArgumentException($"The PEM does not contain an {Family} private key.", nameof(pem));
    }

    // Maps the library's PEM format enum onto BouncyCastle's encoding preference.
    private TFormat ToBcFormat(MLPrivateKeyPemFormat format) => format switch
    {
        MLPrivateKeyPemFormat.Seed => SeedOnly,
        MLPrivateKeyPemFormat.ExpandedKey => EncodingOnly,
        MLPrivateKeyPemFormat.SeedAndExpandedKey => SeedAndEncoding,
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unsupported private-key PEM format."),
    };

    // A key of the wrong length or a bad encoding surfaces from BouncyCastle as an ArgumentException, and any
    // internal CryptoException is caught alongside it, so callers only ever see the library's own exceptions.
    // Null guards and enum mapping both run before the try, so they are never routed through here.
    private static bool IsKeyInputFailure(Exception ex) => ex is ArgumentException or CryptoException;
}
