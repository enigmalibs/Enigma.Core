using Enigma.Core.Asymmetric.PublicKey;

namespace Enigma.Core.Certificates;

/// <summary>
/// Provides every X.509 certificate operation of the library. It adds nothing to the four roles it combines, so code
/// that needs only one of them can depend on that role instead.
/// </summary>
/// <remarks>
/// Certificates, CSRs and CRLs cross this API as PEM-encoded text, and key material as
/// <see cref="RsaKey"/> handles; no BouncyCastle types are exposed. All data is small and structured, so
/// every operation works in memory rather than on streams. A passphrase never reaches this API: an
/// encrypted private-key PEM is unlocked once, at <see cref="RsaKey.ImportPrivateKeyPem"/>, and the
/// resulting handle is what the certificate operations take. (The <see cref="char"/> array on
/// <see cref="IX509CertificateConverter.ExportPkcs12"/> / <see cref="IX509CertificateConverter.ImportPkcs12"/> is
/// unrelated — it protects the PKCS#12 archive itself.)
/// </remarks>
public interface IX509CertificateService
    : IX509CertificateIssuer, IX509CertificateValidator, IX509CertificateInspector, IX509CertificateConverter;
