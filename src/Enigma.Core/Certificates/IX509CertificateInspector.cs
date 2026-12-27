namespace Enigma.Core.Certificates;

/// <summary>Reads the descriptive fields of an X.509 certificate. It makes no statement about its validity.</summary>
/// <remarks>Implemented by the service that <see cref="IX509CertificateServiceFactory"/> creates; see <see cref="IX509CertificateService"/>.</remarks>
public interface IX509CertificateInspector
{
    /// <summary>Reads the descriptive fields from a certificate.</summary>
    /// <param name="certificatePem">The certificate to inspect, PEM-encoded.</param>
    /// <returns>The parsed certificate fields.</returns>
    CertificateInfo GetCertificateInfo(string certificatePem);
}
