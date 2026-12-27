using System;
using Enigma.Core.Internal;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Enigma.Core.Asymmetric.Pqc;

/// <summary>
/// Default <see cref="IMLDsaPemService"/> implementation, backed by BouncyCastle's PKCS#8 / SubjectPublicKeyInfo
/// encoders and the library's shared PEM envelope.
/// </summary>
/// <remarks>
/// Construct directly with <c>new</c> or through <see cref="MLDsaPemServiceFactory"/>; the service is stateless, so
/// an instance is reusable and the parameter set is passed per call. No BouncyCastle type appears on the public
/// surface (principle 1) and no BouncyCastle exception escapes: a structurally invalid PEM or key surfaces as
/// <see cref="ArgumentException"/>, a wrong or missing passphrase as
/// <see cref="System.Security.Cryptography.CryptographicException"/>.
/// </remarks>
public sealed class MLDsaPemService : IMLDsaPemService
{
    private static readonly Codec PemCodec = new();

    /// <inheritdoc />
    public (string publicKeyPem, string privateKeyPem) GenerateKeyPairPem(
        MLDsaParameterSet parameterSet,
        char[]? password = null,
        MLPrivateKeyPemFormat format = MLPrivateKeyPemFormat.Seed)
        => PemCodec.GenerateKeyPairPem(parameterSet, password, format);

    /// <inheritdoc />
    public string ToPublicKeyPem(byte[] publicKey, MLDsaParameterSet parameterSet)
        => PemCodec.ToPublicKeyPem(publicKey, parameterSet);

    /// <inheritdoc />
    public string ToPrivateKeyPem(byte[] privateKey, MLDsaParameterSet parameterSet, char[]? password = null)
        => PemCodec.ToPrivateKeyPem(privateKey, parameterSet, password);

    /// <inheritdoc />
    public (byte[] publicKey, MLDsaParameterSet parameterSet) FromPublicKeyPem(string pem)
        => PemCodec.FromPublicKeyPem(pem);

    /// <inheritdoc />
    public (byte[] privateKey, MLDsaParameterSet parameterSet) FromPrivateKeyPem(string pem, char[]? password = null)
        => PemCodec.FromPrivateKeyPem(pem, password);

    // Binds the shared codec to BouncyCastle's ML-DSA types.
    private sealed class Codec : MLKeyPemCodec<
        MLDsaParameterSet, MLDsaParameters, MLDsaPublicKeyParameters, MLDsaPrivateKeyParameters, MLDsaPrivateKeyParameters.Format>
    {
        protected override string Family => "ML-DSA";

        protected override MLDsaPrivateKeyParameters.Format SeedOnly => MLDsaPrivateKeyParameters.Format.SeedOnly;
        protected override MLDsaPrivateKeyParameters.Format EncodingOnly => MLDsaPrivateKeyParameters.Format.EncodingOnly;
        protected override MLDsaPrivateKeyParameters.Format SeedAndEncoding => MLDsaPrivateKeyParameters.Format.SeedAndEncoding;

        protected override MLDsaParameters ToParameters(MLDsaParameterSet parameterSet)
            => MLParameterSets.ToBcParameters(parameterSet);

        protected override AsymmetricCipherKeyPair GenerateKeyPair(MLDsaParameters parameters)
        {
            var generator = new MLDsaKeyPairGenerator();
            generator.Init(new MLDsaKeyGenerationParameters(SecureRandomProvider.Shared, parameters));
            return generator.GenerateKeyPair();
        }

        protected override MLDsaPrivateKeyParameters WithPreferredFormat(
            MLDsaPrivateKeyParameters key, MLDsaPrivateKeyParameters.Format format)
            => key.WithPreferredFormat(format);

        protected override MLDsaPublicKeyParameters DecodePublicKey(MLDsaParameters parameters, byte[] encoding)
            => MLDsaPublicKeyParameters.FromEncoding(parameters, encoding);

        protected override MLDsaPrivateKeyParameters DecodePrivateKey(MLDsaParameters parameters, byte[] encoding)
            => MLDsaPrivateKeyParameters.FromEncoding(parameters, encoding);

        protected override (byte[] Encoding, MLDsaParameterSet ParameterSet) EncodePublicKey(
            MLDsaPublicKeyParameters key, string paramName)
            => (key.GetEncoded(), MLParameterSets.FromBcParameters(key.Parameters, paramName));

        protected override (byte[] Encoding, MLDsaParameterSet ParameterSet) EncodePrivateKey(
            MLDsaPrivateKeyParameters key, string paramName)
            => (key.GetEncoded(), MLParameterSets.FromBcParameters(key.Parameters, paramName));
    }
}
