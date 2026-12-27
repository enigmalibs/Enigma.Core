using System;
using Enigma.Core.Asymmetric.PublicKey;

namespace Enigma.Core.Certificates;

/// <summary>
/// Creates X.509 certificates: self-signed ones, certificate signing requests (CSR / PKCS#10), and certificates
/// issued from such a request.
/// </summary>
/// <remarks>Implemented by the service that <see cref="IX509CertificateServiceFactory"/> creates; see <see cref="IX509CertificateService"/>.</remarks>
public interface IX509CertificateIssuer
{
    /// <summary>Generates a self-signed X.509 certificate for the given subject and key.</summary>
    /// <param name="subjectDistinguishedName">The subject (and, being self-signed, issuer) distinguished name.</param>
    /// <param name="privateKey">The private key that both certifies the subject and signs the certificate.</param>
    /// <param name="notBefore">The inclusive start of the certificate's validity period.</param>
    /// <param name="notAfter">The inclusive end of the certificate's validity period.</param>
    /// <param name="signatureAlgorithm">The algorithm used to sign the certificate. Defaults to <see cref="RsaSignatureAlgorithm.Sha256WithRsa"/>.</param>
    /// <param name="options">Optional X.509 v3 extensions (CA flag, key usage, subject alternative names) to embed, or <see langword="null"/> to embed none.</param>
    /// <returns>The self-signed certificate, PEM-encoded.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="subjectDistinguishedName"/> or <paramref name="privateKey"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="subjectDistinguishedName"/> is malformed, <paramref name="privateKey"/> holds only a public key, or <paramref name="notAfter"/> is not later than <paramref name="notBefore"/>.</exception>
    string GenerateSelfSignedCertificate(string subjectDistinguishedName, RsaKey privateKey, DateTimeOffset notBefore, DateTimeOffset notAfter, RsaSignatureAlgorithm signatureAlgorithm = RsaSignatureAlgorithm.Sha256WithRsa, X509CertificateOptions? options = null);

    /// <summary>Generates a PKCS#10 certificate signing request (CSR) for the given subject and key.</summary>
    /// <param name="subjectDistinguishedName">The subject distinguished name to request a certificate for.</param>
    /// <param name="privateKey">The private key whose public half is certified and which signs the request.</param>
    /// <param name="signatureAlgorithm">The algorithm used to sign the request. Defaults to <see cref="RsaSignatureAlgorithm.Sha256WithRsa"/>.</param>
    /// <returns>The certificate signing request, PEM-encoded.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="subjectDistinguishedName"/> or <paramref name="privateKey"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="subjectDistinguishedName"/> is malformed, or <paramref name="privateKey"/> holds only a public key.</exception>
    string GenerateCertificateSigningRequest(string subjectDistinguishedName, RsaKey privateKey, RsaSignatureAlgorithm signatureAlgorithm = RsaSignatureAlgorithm.Sha256WithRsa);

    /// <summary>Determines whether a certificate signing request is well-formed and carries a valid self-signature.</summary>
    /// <param name="certificateSigningRequestPem">The certificate signing request to verify, PEM-encoded.</param>
    /// <returns><see langword="true"/> if the CSR parses and its signature verifies against its own embedded public key; otherwise <see langword="false"/>.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="certificateSigningRequestPem"/> is empty or is not a well-formed CSR PEM.</exception>
    bool IsCertificateSigningRequestValid(string certificateSigningRequestPem);

    /// <summary>Issues a certificate by signing a certificate signing request with an issuer's certificate and key.</summary>
    /// <param name="certificateSigningRequestPem">The CSR to issue a certificate for, PEM-encoded.</param>
    /// <param name="issuerCertificatePem">The issuing (CA) certificate, PEM-encoded; its subject becomes the issued certificate's issuer.</param>
    /// <param name="issuerPrivateKey">The issuer's private key, used to sign the issued certificate.</param>
    /// <param name="notBefore">The inclusive start of the issued certificate's validity period.</param>
    /// <param name="notAfter">The inclusive end of the issued certificate's validity period.</param>
    /// <param name="signatureAlgorithm">The algorithm used to sign the issued certificate. Defaults to <see cref="RsaSignatureAlgorithm.Sha256WithRsa"/>.</param>
    /// <param name="options">Optional X.509 v3 extensions (CA flag, key usage, subject alternative names) to embed on the issued certificate, or <see langword="null"/> to embed none.</param>
    /// <returns>The issued certificate, PEM-encoded.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="issuerPrivateKey"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// An input PEM is empty or malformed; <paramref name="issuerPrivateKey"/> holds only a public key or does not
    /// belong to the issuer certificate; the issuer certificate is not a certificate authority; or
    /// <paramref name="notAfter"/> is not later than <paramref name="notBefore"/>.
    /// </exception>
    /// <exception cref="System.Security.Cryptography.CryptographicException">The CSR's own signature is invalid.</exception>
    string IssueCertificate(string certificateSigningRequestPem, string issuerCertificatePem, RsaKey issuerPrivateKey, DateTimeOffset notBefore, DateTimeOffset notAfter, RsaSignatureAlgorithm signatureAlgorithm = RsaSignatureAlgorithm.Sha256WithRsa, X509CertificateOptions? options = null);
}
