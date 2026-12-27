using System;
using Enigma.Core.Internal;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Enigma.Core.Asymmetric.Pqc;

/// <summary>
/// Default <see cref="IMLKemPemService"/> implementation, backed by BouncyCastle's PKCS#8 / SubjectPublicKeyInfo
/// encoders and the library's shared PEM envelope.
/// </summary>
/// <remarks>
/// Construct directly with <c>new</c> or through <see cref="MLKemPemServiceFactory"/>; the service is stateless, so
/// an instance is reusable and the parameter set is passed per call. No BouncyCastle type appears on the public
/// surface (principle 1) and no BouncyCastle exception escapes: a structurally invalid PEM or key surfaces as
/// <see cref="ArgumentException"/>, a wrong or missing passphrase as
/// <see cref="System.Security.Cryptography.CryptographicException"/>.
/// </remarks>
public sealed class MLKemPemService : IMLKemPemService
{
    private static readonly Codec PemCodec = new();

    /// <inheritdoc />
    public (string publicKeyPem, string privateKeyPem) GenerateKeyPairPem(
        MLKemParameterSet parameterSet,
        char[]? password = null,
        MLPrivateKeyPemFormat format = MLPrivateKeyPemFormat.Seed)
        => PemCodec.GenerateKeyPairPem(parameterSet, password, format);

    /// <inheritdoc />
    public string ToPublicKeyPem(byte[] publicKey, MLKemParameterSet parameterSet)
        => PemCodec.ToPublicKeyPem(publicKey, parameterSet);

    /// <inheritdoc />
    public string ToPrivateKeyPem(byte[] privateKey, MLKemParameterSet parameterSet, char[]? password = null)
        => PemCodec.ToPrivateKeyPem(privateKey, parameterSet, password);

    /// <inheritdoc />
    public (byte[] publicKey, MLKemParameterSet parameterSet) FromPublicKeyPem(string pem)
        => PemCodec.FromPublicKeyPem(pem);

    /// <inheritdoc />
    public (byte[] privateKey, MLKemParameterSet parameterSet) FromPrivateKeyPem(string pem, char[]? password = null)
        => PemCodec.FromPrivateKeyPem(pem, password);

    // Binds the shared codec to BouncyCastle's ML-KEM types.
    private sealed class Codec : MLKeyPemCodec<
        MLKemParameterSet, MLKemParameters, MLKemPublicKeyParameters, MLKemPrivateKeyParameters, MLKemPrivateKeyParameters.Format>
    {
        protected override string Family => "ML-KEM";

        protected override MLKemPrivateKeyParameters.Format SeedOnly => MLKemPrivateKeyParameters.Format.SeedOnly;
        protected override MLKemPrivateKeyParameters.Format EncodingOnly => MLKemPrivateKeyParameters.Format.EncodingOnly;
        protected override MLKemPrivateKeyParameters.Format SeedAndEncoding => MLKemPrivateKeyParameters.Format.SeedAndEncoding;

        protected override MLKemParameters ToParameters(MLKemParameterSet parameterSet)
            => MLParameterSets.ToBcParameters(parameterSet);

        protected override AsymmetricCipherKeyPair GenerateKeyPair(MLKemParameters parameters)
        {
            var generator = new MLKemKeyPairGenerator();
            generator.Init(new MLKemKeyGenerationParameters(SecureRandomProvider.Shared, parameters));
            return generator.GenerateKeyPair();
        }

        protected override MLKemPrivateKeyParameters WithPreferredFormat(
            MLKemPrivateKeyParameters key, MLKemPrivateKeyParameters.Format format)
            => key.WithPreferredFormat(format);

        protected override MLKemPublicKeyParameters DecodePublicKey(MLKemParameters parameters, byte[] encoding)
            => MLKemPublicKeyParameters.FromEncoding(parameters, encoding);

        protected override MLKemPrivateKeyParameters DecodePrivateKey(MLKemParameters parameters, byte[] encoding)
            => MLKemPrivateKeyParameters.FromEncoding(parameters, encoding);

        protected override (byte[] Encoding, MLKemParameterSet ParameterSet) EncodePublicKey(
            MLKemPublicKeyParameters key, string paramName)
            => (key.GetEncoded(), MLParameterSets.FromBcParameters(key.Parameters, paramName));

        protected override (byte[] Encoding, MLKemParameterSet ParameterSet) EncodePrivateKey(
            MLKemPrivateKeyParameters key, string paramName)
            => (key.GetEncoded(), MLParameterSets.FromBcParameters(key.Parameters, paramName));
    }
}
