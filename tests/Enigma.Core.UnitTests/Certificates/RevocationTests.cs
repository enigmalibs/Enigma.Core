using System;
using System.Security.Cryptography;
using Enigma.Core.Certificates;
using Xunit;

namespace Enigma.Core.UnitTests.Certificates;

/// <summary>
/// CRL-based revocation over the PEM contract: <c>IsRevoked</c> parses the CRL, verifies it was signed by the
/// named issuer, and reports whether the certificate's serial is listed. Revocation is a distinct check —
/// <c>ValidateChain</c> deliberately performs none — and the signed CRL fixtures come from the test-side
/// <see cref="TestCrlBuilder"/> (CRL generation has no product API by design).
/// </summary>
[Collection(CertificateKeyCollection.Name)]
public class RevocationTests(CertificateKeyFixture keys)
{
    private static readonly X509CertificateOptions CaOptions = new()
    {
        IsCertificateAuthority = true,
        KeyUsage = X509KeyUsage.KeyCertSign | X509KeyUsage.CrlSign,
    };

    private static DateTimeOffset Ago(int days) => DateTimeOffset.UtcNow.AddDays(-days);
    private static DateTimeOffset FromNow(int days) => DateTimeOffset.UtcNow.AddDays(days);

    // TestCrlBuilder signs CRLs with BouncyCastle directly (CRL generation has no product API), and the test
    // project cannot see RsaKey's internal BouncyCastle key, so the signing key reaches it as a PEM.
    private string RootKeyPem => keys.RootPrivateKey.ExportPrivateKeyPem();
    private string UnrelatedRootKeyPem => keys.UnrelatedRootPrivateKey.ExportPrivateKeyPem();

    // Root CA + a leaf issued directly by it, so a single root-signed CRL covers the whole (two-level) path.
    private (string rootPem, string leafPem) RootAndLeaf()
    {
        var service = keys.NewService();
        var rootPem = service.GenerateSelfSignedCertificate("CN=Root CA", keys.RootPrivateKey, Ago(1), FromNow(3650), options: CaOptions);
        var csr = service.GenerateCertificateSigningRequest("CN=revocable.example.com", keys.LeafPrivateKey);
        var leafPem = service.IssueCertificate(csr, rootPem, keys.RootPrivateKey, Ago(1), FromNow(365));
        return (rootPem, leafPem);
    }

    [Fact]
    public void IsRevoked_RevokedLeaf_ReturnsTrue()
    {
        var (rootPem, leafPem) = RootAndLeaf();
        var crlPem = TestCrlBuilder.CreateCrl(rootPem, RootKeyPem, leafPem);

        Assert.True(keys.NewService().IsRevoked(leafPem, crlPem, rootPem));
    }

    [Fact]
    public void IsRevoked_UnrevokedLeaf_AgainstEmptyCrl_ReturnsFalse()
    {
        var (rootPem, leafPem) = RootAndLeaf();
        var emptyCrlPem = TestCrlBuilder.CreateCrl(rootPem, RootKeyPem);

        Assert.False(keys.NewService().IsRevoked(leafPem, emptyCrlPem, rootPem));
    }

    [Fact]
    public void IsRevoked_UnrevokedLeaf_AgainstCrlRevokingOthers_ReturnsFalse()
    {
        var (rootPem, leafPem) = RootAndLeaf();
        // A CRL that revokes a *different* certificate (the root itself) must not mark the leaf revoked.
        var crlPem = TestCrlBuilder.CreateCrl(rootPem, RootKeyPem, rootPem);

        Assert.False(keys.NewService().IsRevoked(leafPem, crlPem, rootPem));
    }

    [Fact]
    public void IsRevoked_CrlSignedByWrongIssuer_ThrowsCryptographicException()
    {
        var (rootPem, leafPem) = RootAndLeaf();
        // A self-consistent CRL from an unrelated CA — its signature will not verify against the real root's key.
        var unrelatedRootPem = keys.NewService().GenerateSelfSignedCertificate(
            "CN=Unrelated Root CA", keys.UnrelatedRootPrivateKey, Ago(1), FromNow(3650), options: CaOptions);
        var foreignCrlPem = TestCrlBuilder.CreateCrl(unrelatedRootPem, UnrelatedRootKeyPem, leafPem);

        Assert.Throws<CryptographicException>(() => keys.NewService().IsRevoked(leafPem, foreignCrlPem, rootPem));
    }

    [Fact]
    public void IsRevoked_CrlSignedWithMismatchedKeyType_ThrowsCryptographicException()
    {
        var (rootPem, leafPem) = RootAndLeaf();
        // An Ed25519-signed CRL verified against the RSA issuer: the key-type mismatch must surface as a
        // CryptographicException, never a raw BouncyCastle/cast exception.
        var ed25519CrlPem = TestCrlBuilder.CreateEd25519SignedCrl(rootPem, leafPem);

        Assert.Throws<CryptographicException>(() => keys.NewService().IsRevoked(leafPem, ed25519CrlPem, rootPem));
    }

    [Fact]
    public void IsRevoked_CrlWithUnknownSignatureAlgorithm_ThrowsCryptographicException()
    {
        var (rootPem, leafPem) = RootAndLeaf();
        // A CRL that parses cleanly but whose signature-algorithm OID no verifier recognises must surface as a
        // CryptographicException, never a raw BouncyCastle SecurityUtilityException ("Signing mechanism … not recognised.").
        var crlPem = TestCrlBuilder.CreateCrlWithUnknownSignatureAlgorithm(rootPem, RootKeyPem, leafPem);

        Assert.Throws<CryptographicException>(() => keys.NewService().IsRevoked(leafPem, crlPem, rootPem));
    }

    // ---- a CRL that cannot answer the question must throw, never report "not revoked" ----

    [Fact]
    public void IsRevoked_ExpiredCrl_ThrowsCryptographicException()
    {
        var (rootPem, leafPem) = RootAndLeaf();
        var expiredCrlPem = TestCrlBuilder.CreateCrl(rootPem, RootKeyPem, Ago(10), Ago(3));

        Assert.Contains("expired", Assert.Throws<CryptographicException>(
            () => keys.NewService().IsRevoked(leafPem, expiredCrlPem, rootPem)).Message);
    }

    [Fact]
    public void IsRevoked_NotYetValidCrl_ThrowsCryptographicException()
    {
        var (rootPem, leafPem) = RootAndLeaf();
        var futureCrlPem = TestCrlBuilder.CreateCrl(rootPem, RootKeyPem, FromNow(3), FromNow(10));

        Assert.Contains("not yet valid", Assert.Throws<CryptographicException>(
            () => keys.NewService().IsRevoked(leafPem, futureCrlPem, rootPem)).Message);
    }

    [Fact]
    public void IsRevoked_CrlWithoutNextUpdate_ThrowsCryptographicException()
    {
        var (rootPem, leafPem) = RootAndLeaf();
        var openEndedCrlPem = TestCrlBuilder.CreateCrl(rootPem, RootKeyPem, Ago(1), nextUpdate: null);

        Assert.Contains("next-update", Assert.Throws<CryptographicException>(
            () => keys.NewService().IsRevoked(leafPem, openEndedCrlPem, rootPem)).Message);
    }

    [Fact]
    public void IsRevoked_CertificateFromAnotherIssuer_ThrowsCryptographicException()
    {
        var (rootPem, _) = RootAndLeaf();
        var service = keys.NewService();
        var otherRootPem = service.GenerateSelfSignedCertificate(
            "CN=Unrelated Root CA", keys.UnrelatedRootPrivateKey, Ago(1), FromNow(3650), options: CaOptions);
        // The CRL is genuine and current, but its issuer never issued this certificate.
        var crlPem = TestCrlBuilder.CreateCrl(rootPem, RootKeyPem);

        Assert.Contains("issuer", Assert.Throws<CryptographicException>(
            () => service.IsRevoked(otherRootPem, crlPem, rootPem)).Message);
    }

    [Fact]
    public void IsRevoked_ExplicitTime_IsTheTimeTheCrlMustBeCurrentAt()
    {
        var (rootPem, leafPem) = RootAndLeaf();
        var service = keys.NewService();
        var pastCrlPem = TestCrlBuilder.CreateCrl(rootPem, RootKeyPem, Ago(10), Ago(3), leafPem);
        var currentCrlPem = TestCrlBuilder.CreateCrl(rootPem, RootKeyPem, Ago(1), FromNow(1), leafPem);

        // Expired today, but current five days ago...
        Assert.True(service.IsRevoked(leafPem, pastCrlPem, rootPem, Ago(5)));
        // ...and the other way round.
        Assert.Throws<CryptographicException>(() => service.IsRevoked(leafPem, currentCrlPem, rootPem, Ago(5)));
    }

    [Fact]
    public void IsRevoked_MalformedCrlPem_Throws()
    {
        var (rootPem, leafPem) = RootAndLeaf();

        Assert.Throws<ArgumentException>(() => keys.NewService().IsRevoked(leafPem, "not a crl", rootPem));
    }

    [Fact]
    public void ValidateChain_PerformsNoRevocationCheck()
    {
        var (rootPem, leafPem) = RootAndLeaf();
        var crlPem = TestCrlBuilder.CreateCrl(rootPem, RootKeyPem, leafPem);
        var service = keys.NewService();

        // The leaf is genuinely revoked by the CRL...
        Assert.True(service.IsRevoked(leafPem, crlPem, rootPem));
        // ...yet ValidateChain, which does no revocation checking, still reports the otherwise-valid chain as valid.
        Assert.True(service.ValidateChain(leafPem, [rootPem]));
    }
}
