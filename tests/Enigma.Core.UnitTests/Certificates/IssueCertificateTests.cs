using System;
using Enigma.Core.Asymmetric.PublicKey;
using Enigma.Core.Certificates;
using Xunit;

namespace Enigma.Core.UnitTests.Certificates;

/// <summary>
/// Issuance of a certificate from a CSR over the PEM contract: the issued leaf carries the CA's subject as its
/// issuer and the CSR's subject as its own, and a CA-capable three-level hierarchy can be built (its end-to-end
/// path validation lands with chain validation in the next phase). Issuance also verifies the CSR internally and
/// rejects a malformed one.
/// </summary>
[Collection(CertificateKeyCollection.Name)]
public class IssueCertificateTests(CertificateKeyFixture keys)
{
    private static readonly DateTimeOffset NotBefore = new(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset NotAfter = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private static readonly X509CertificateOptions CaOptions = new()
    {
        IsCertificateAuthority = true,
        KeyUsage = X509KeyUsage.KeyCertSign | X509KeyUsage.CrlSign,
    };

    [Fact]
    public void IssueCertificate_IssuerIsCaSubject_SubjectIsCsrSubject()
    {
        var service = keys.NewService();
        var caPem = service.GenerateSelfSignedCertificate("CN=Test CA", keys.RootPrivateKey, NotBefore, NotAfter, options: CaOptions);
        var csrPem = service.GenerateCertificateSigningRequest("CN=leaf.example.com,O=CSR Org", keys.LeafPrivateKey);

        var leafPem = service.IssueCertificate(csrPem, caPem, keys.RootPrivateKey, NotBefore, NotAfter);

        var caInfo = service.GetCertificateInfo(caPem);
        var leafInfo = service.GetCertificateInfo(leafPem);
        Assert.Equal(caInfo.Subject, leafInfo.Issuer);
        Assert.Contains("CN=leaf.example.com", leafInfo.Subject);
        Assert.Contains("O=CSR Org", leafInfo.Subject);
    }

    [Fact]
    public void IssueCertificate_LeafHasOwnSerialNotSharedWithIssuer()
    {
        var service = keys.NewService();
        var caPem = service.GenerateSelfSignedCertificate("CN=CA", keys.RootPrivateKey, NotBefore, NotAfter, options: CaOptions);
        var csrPem = service.GenerateCertificateSigningRequest("CN=Leaf", keys.LeafPrivateKey);

        var leafPem = service.IssueCertificate(csrPem, caPem, keys.RootPrivateKey, NotBefore, NotAfter);

        Assert.NotEqual(service.GetCertificateInfo(caPem).SerialNumber, service.GetCertificateInfo(leafPem).SerialNumber);
    }

    [Fact]
    public void IssueCertificate_BuildsThreeLevelHierarchy()
    {
        var service = keys.NewService();

        var rootPem = service.GenerateSelfSignedCertificate(
            "CN=Root CA", keys.RootPrivateKey, NotBefore, NotAfter, options: CaOptions);

        var intermediateCsr = service.GenerateCertificateSigningRequest("CN=Intermediate CA", keys.IntermediatePrivateKey);
        var intermediatePem = service.IssueCertificate(
            intermediateCsr, rootPem, keys.RootPrivateKey, NotBefore, NotAfter, options: CaOptions);

        var leafCsr = service.GenerateCertificateSigningRequest("CN=leaf.example.com", keys.LeafPrivateKey);
        var leafPem = service.IssueCertificate(
            leafCsr, intermediatePem, keys.IntermediatePrivateKey, NotBefore, NotAfter);

        var rootInfo = service.GetCertificateInfo(rootPem);
        var intermediateInfo = service.GetCertificateInfo(intermediatePem);
        var leafInfo = service.GetCertificateInfo(leafPem);

        Assert.Equal(rootInfo.Subject, rootInfo.Issuer);                     // self-signed root
        Assert.Equal(rootInfo.Subject, intermediateInfo.Issuer);            // intermediate issued by root
        Assert.Equal(intermediateInfo.Subject, leafInfo.Issuer);           // leaf issued by intermediate
        Assert.Contains("CN=leaf.example.com", leafInfo.Subject);
    }

    [Fact]
    public void IssueCertificate_MalformedCsr_Throws()
    {
        var service = keys.NewService();
        var caPem = service.GenerateSelfSignedCertificate("CN=CA", keys.RootPrivateKey, NotBefore, NotAfter, options: CaOptions);

        Assert.Throws<ArgumentException>(() =>
            service.IssueCertificate("not a csr pem", caPem, keys.RootPrivateKey, NotBefore, NotAfter));
    }

    [Fact]
    public void IssueCertificate_MalformedIssuerCertificate_Throws()
    {
        var service = keys.NewService();
        var csrPem = service.GenerateCertificateSigningRequest("CN=Leaf", keys.LeafPrivateKey);

        Assert.Throws<ArgumentException>(() =>
            service.IssueCertificate(csrPem, "not a certificate", keys.RootPrivateKey, NotBefore, NotAfter));
    }

    // ---- inputs that disagree: the result could never validate, so issuance refuses them ----

    [Fact]
    public void IssueCertificate_KeyOfAnotherIssuer_ThrowsArgumentExceptionNamingTheKey()
    {
        var service = keys.NewService();
        var caPem = service.GenerateSelfSignedCertificate("CN=CA", keys.RootPrivateKey, NotBefore, NotAfter, options: CaOptions);
        var csrPem = service.GenerateCertificateSigningRequest("CN=Leaf", keys.LeafPrivateKey);

        Assert.Equal("issuerPrivateKey", Assert.Throws<ArgumentException>(() =>
            service.IssueCertificate(csrPem, caPem, keys.UnrelatedRootPrivateKey, NotBefore, NotAfter)).ParamName);
    }

    [Theory]
    [InlineData(null)]    // no basic constraints at all
    [InlineData(false)]   // explicitly not a CA
    public void IssueCertificate_IssuerIsNotACa_ThrowsArgumentExceptionNamingTheCertificate(bool? isCertificateAuthority)
    {
        var service = keys.NewService();
        var notACaPem = service.GenerateSelfSignedCertificate("CN=Not A CA", keys.RootPrivateKey, NotBefore, NotAfter,
            options: new X509CertificateOptions { IsCertificateAuthority = isCertificateAuthority });
        var csrPem = service.GenerateCertificateSigningRequest("CN=Leaf", keys.LeafPrivateKey);

        Assert.Equal("issuerCertificatePem", Assert.Throws<ArgumentException>(() =>
            service.IssueCertificate(csrPem, notACaPem, keys.RootPrivateKey, NotBefore, NotAfter)).ParamName);
    }

    [Fact]
    public void IssueCertificate_IssuerKeyOfUnknownAlgorithm_ThrowsArgumentException()
    {
        var service = keys.NewService();
        var der = service.ExportCertificateToDer(
            service.GenerateSelfSignedCertificate("CN=CA", keys.RootPrivateKey, NotBefore, NotAfter, options: CaOptions));
        // Turn the subject key's rsaEncryption OID (1.2.840.113549.1.1.1) into one no provider knows. BouncyCastle
        // cannot decode such a key and raises a type of its own, which must not reach the caller.
        byte[] rsaEncryption = [0x06, 0x09, 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x0D, 0x01, 0x01, 0x01];
        der[der.AsSpan().IndexOf(rsaEncryption) + rsaEncryption.Length - 1] = 0x7F;
        var csrPem = service.GenerateCertificateSigningRequest("CN=Leaf", keys.LeafPrivateKey);

        Assert.Equal("issuerPrivateKey", Assert.Throws<ArgumentException>(() => service.IssueCertificate(
            csrPem, service.ImportCertificateFromDer(der), keys.RootPrivateKey, NotBefore, NotAfter)).ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Generation_EmptyOrInvertedValidityPeriod_ThrowsArgumentExceptionNamingTheEnd(int daysAfterStart)
    {
        var service = keys.NewService();
        var caPem = service.GenerateSelfSignedCertificate("CN=CA", keys.RootPrivateKey, NotBefore, NotAfter, options: CaOptions);
        var csrPem = service.GenerateCertificateSigningRequest("CN=Leaf", keys.LeafPrivateKey);
        var end = NotBefore.AddDays(daysAfterStart);

        Assert.Equal("notAfter", Assert.Throws<ArgumentException>(() =>
            service.GenerateSelfSignedCertificate("CN=CA", keys.RootPrivateKey, NotBefore, end)).ParamName);
        Assert.Equal("notAfter", Assert.Throws<ArgumentException>(() =>
            service.IssueCertificate(csrPem, caPem, keys.RootPrivateKey, NotBefore, end)).ParamName);
    }

    [Fact]
    public void IssueCertificate_NullIssuerPrivateKey_Throws()
    {
        var service = keys.NewService();
        var caPem = service.GenerateSelfSignedCertificate("CN=CA", keys.RootPrivateKey, NotBefore, NotAfter, options: CaOptions);
        var csrPem = service.GenerateCertificateSigningRequest("CN=Leaf", keys.LeafPrivateKey);

        Assert.Equal("issuerPrivateKey", Assert.Throws<ArgumentNullException>(() =>
            service.IssueCertificate(csrPem, caPem, null!, NotBefore, NotAfter)).ParamName);
    }

    [Fact]
    public void IssueCertificate_PublicOnlyIssuerKey_ThrowsArgumentExceptionNamingTheKey()
    {
        var service = keys.NewService();
        var caPem = service.GenerateSelfSignedCertificate("CN=CA", keys.RootPrivateKey, NotBefore, NotAfter, options: CaOptions);
        var csrPem = service.GenerateCertificateSigningRequest("CN=Leaf", keys.LeafPrivateKey);
        var publicOnly = RsaKey.ImportPublicKeyPem(keys.RootPrivateKey.ExportPublicKeyPem());

        Assert.Equal("issuerPrivateKey", Assert.Throws<ArgumentException>(() =>
            service.IssueCertificate(csrPem, caPem, publicOnly, NotBefore, NotAfter)).ParamName);
    }
}
