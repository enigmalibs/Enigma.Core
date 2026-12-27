using System;
using System.Collections.Generic;

namespace Enigma.Core.Certificates;

/// <summary>
/// Decides whether an X.509 certificate can be trusted: chain validation against a set of trusted roots, and
/// revocation checking against a certificate revocation list (CRL). The two are independent; a complete check
/// needs both.
/// </summary>
/// <remarks>Implemented by the service that <see cref="IX509CertificateServiceFactory"/> creates; see <see cref="IX509CertificateService"/>.</remarks>
public interface IX509CertificateValidator
{
    /// <summary>Validates that a certificate chains to one of the supplied trusted roots.</summary>
    /// <param name="certificatePem">The leaf certificate to validate, PEM-encoded.</param>
    /// <param name="trustedRootPems">The trusted root (anchor) certificates, PEM-encoded.</param>
    /// <param name="intermediatePems">Additional untrusted intermediate certificates that may be needed to build the chain, PEM-encoded, or <see langword="null"/> if none.</param>
    /// <returns><see langword="true"/> if a valid chain to a trusted root can be built; otherwise <see langword="false"/>.</returns>
    /// <remarks>
    /// Signatures, validity periods (at the current time) and the CA constraints along the path are checked; the
    /// trusted roots themselves are taken as given.
    /// <b>Revocation is not</b>: a revoked certificate still validates here. Check it separately with
    /// <see cref="IsRevoked(string, string, string)"/>, once per certificate of the path. Host names are not
    /// compared either.
    /// </remarks>
    bool ValidateChain(string certificatePem, IReadOnlyList<string> trustedRootPems, IReadOnlyList<string>? intermediatePems = null);

    /// <summary>Determines whether a certificate is revoked according to a certificate revocation list (CRL).</summary>
    /// <param name="certificatePem">The certificate to check, PEM-encoded.</param>
    /// <param name="crlPem">The certificate revocation list, PEM-encoded.</param>
    /// <param name="issuerCertificatePem">The issuer certificate whose key signed the CRL, used to verify the CRL's authenticity, PEM-encoded.</param>
    /// <returns><see langword="true"/> if the certificate is listed as revoked; otherwise <see langword="false"/>.</returns>
    /// <remarks>
    /// The CRL must be current at the time of the call; see
    /// <see cref="IsRevoked(string, string, string, DateTimeOffset)"/> for everything that is checked.
    /// </remarks>
    /// <exception cref="ArgumentException">An input PEM is empty or malformed.</exception>
    /// <exception cref="System.Security.Cryptography.CryptographicException">The CRL cannot be relied on for this certificate.</exception>
    bool IsRevoked(string certificatePem, string crlPem, string issuerCertificatePem);

    /// <summary>
    /// Determines whether a certificate is revoked according to a certificate revocation list (CRL), requiring
    /// the CRL to be current at a given time.
    /// </summary>
    /// <param name="certificatePem">The certificate to check, PEM-encoded.</param>
    /// <param name="crlPem">The certificate revocation list, PEM-encoded.</param>
    /// <param name="issuerCertificatePem">The issuer certificate whose key signed the CRL, used to verify the CRL's authenticity, PEM-encoded.</param>
    /// <param name="validationTime">The time at which the CRL must be current.</param>
    /// <returns><see langword="true"/> if the certificate is listed as revoked; otherwise <see langword="false"/>.</returns>
    /// <remarks>
    /// <para>
    /// A CRL that cannot answer the question is an error, never a <see langword="false"/>. The CRL's signature must
    /// verify with the issuer certificate's key, <paramref name="validationTime"/> must lie between its
    /// <c>thisUpdate</c> and <c>nextUpdate</c> (a CRL without <c>nextUpdate</c> is refused, since it could be
    /// replayed forever), and it must be issued under the name that issued the certificate.
    /// </para>
    /// <para>
    /// The issuer certificate itself is taken as trusted: validate it with <see cref="ValidateChain"/>. Delta,
    /// indirect and partitioned CRLs are not interpreted; pass a complete CRL.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentException">An input PEM is empty or malformed.</exception>
    /// <exception cref="System.Security.Cryptography.CryptographicException">
    /// The CRL's signature does not verify, the CRL is not current at <paramref name="validationTime"/>, or it was
    /// issued by another authority than the certificate.
    /// </exception>
    bool IsRevoked(string certificatePem, string crlPem, string issuerCertificatePem, DateTimeOffset validationTime);
}
