using System;
using System.Collections.Generic;
using Enigma.Core.Asymmetric.PublicKey;

namespace Enigma.Core.Certificates;

/// <summary>
/// Converts X.509 certificates between PEM, the format of the rest of the API, and the two binary formats: PKCS#12
/// (PFX) archives, which also carry the private key, and DER.
/// </summary>
/// <remarks>Implemented by the service that <see cref="IX509CertificateServiceFactory"/> creates; see <see cref="IX509CertificateService"/>.</remarks>
public interface IX509CertificateConverter
{
    /// <summary>Bundles a certificate and its private key (optionally with a chain) into a password-protected PKCS#12 (PFX).</summary>
    /// <param name="certificatePem">The end-entity certificate to bundle, PEM-encoded.</param>
    /// <param name="privateKey">The private key matching the certificate.</param>
    /// <param name="password">The passphrase protecting the produced PKCS#12. May be empty; must not be <see langword="null"/>.</param>
    /// <param name="chainPems">Additional chain certificates to include (for example the issuing CA), PEM-encoded, or <see langword="null"/> for none.</param>
    /// <returns>The PKCS#12 (PFX) archive. PKCS#12 is a binary format, so this is the one documented exception to the all-PEM contract.</returns>
    /// <remarks>
    /// The key and the certificates are encrypted with AES-256-CBC under a PBKDF2-HMAC-SHA256 key. The iteration
    /// count is only 1024, far below that of an encrypted private-key PEM, so the archive is only as strong as
    /// <paramref name="password"/>: use a long random one.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="privateKey"/> or <paramref name="password"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">An input PEM is empty or malformed, or <paramref name="privateKey"/> holds only a public key.</exception>
    byte[] ExportPkcs12(string certificatePem, RsaKey privateKey, char[] password, IReadOnlyList<string>? chainPems = null);

    /// <summary>Extracts the end-entity certificate and its private key from a password-protected PKCS#12 (PFX).</summary>
    /// <param name="pkcs12">The PKCS#12 (PFX) archive.</param>
    /// <param name="password">The passphrase unlocking the PKCS#12. May be empty; must not be <see langword="null"/>.</param>
    /// <returns>
    /// The extracted certificate (PEM-encoded) and a handle over its private key. The key is handed back as a
    /// <see cref="RsaKey"/> directly, so no private-key PEM is written or re-parsed on this path; call
    /// <see cref="RsaKey.ExportPrivateKeyPem"/> on the result if a PEM file is what you want.
    /// </returns>
    /// <exception cref="System.Security.Cryptography.CryptographicException">The PKCS#12 cannot be read with the supplied password (wrong password or corrupt archive).</exception>
    /// <exception cref="ArgumentException"><paramref name="pkcs12"/> is empty, contains no key entry with a certificate, or holds a key entry that is not an RSA private key.</exception>
    (string certificatePem, RsaKey privateKey) ImportPkcs12(byte[] pkcs12, char[] password);

    /// <summary>Converts a PEM-encoded certificate to its raw DER (binary) encoding.</summary>
    /// <param name="certificatePem">The certificate to convert, PEM-encoded.</param>
    /// <returns>The DER-encoded certificate bytes. DER is a binary format, so this is a documented exception to the all-PEM contract.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="certificatePem"/> is empty or malformed.</exception>
    byte[] ExportCertificateToDer(string certificatePem);

    /// <summary>Converts a raw DER-encoded certificate to PEM.</summary>
    /// <param name="derEncodedCertificate">The DER-encoded certificate bytes.</param>
    /// <returns>The certificate, PEM-encoded.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="derEncodedCertificate"/> is empty or is not a well-formed DER certificate.</exception>
    string ImportCertificateFromDer(byte[] derEncodedCertificate);
}
