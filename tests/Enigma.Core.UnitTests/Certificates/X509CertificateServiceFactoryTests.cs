using System;
using System.Linq;
using System.Reflection;
using Enigma.Core.Certificates;
using Xunit;

namespace Enigma.Core.UnitTests.Certificates;

/// <summary>The parameterless X.509 factory creates fresh <see cref="X509CertificateService"/> instances.</summary>
public class X509CertificateServiceFactoryTests
{
    private readonly IX509CertificateServiceFactory _factory = new X509CertificateServiceFactory();

    [Fact]
    public void CreateX509CertificateService_ReturnsX509CertificateService()
        => Assert.IsType<X509CertificateService>(_factory.CreateX509CertificateService());

    [Fact]
    public void CreateX509CertificateService_ReturnsFreshInstancePerCall()
        => Assert.NotSame(_factory.CreateX509CertificateService(), _factory.CreateX509CertificateService());

    // A member added to the composite would be out of reach for code that depends on a role.
    [Fact]
    public void ServiceInterface_DeclaresNothingBeyondItsFourRoles()
    {
        Type[] roles =
        [
            typeof(IX509CertificateIssuer), typeof(IX509CertificateValidator),
            typeof(IX509CertificateInspector), typeof(IX509CertificateConverter),
        ];

        Assert.Empty(typeof(IX509CertificateService).GetMembers());
        Assert.Equal(roles.ToHashSet(), typeof(IX509CertificateService).GetInterfaces().ToHashSet());

        // Together the roles carry the whole public surface of the service class.
        var declared = roles.SelectMany(role => role.GetMethods()).Select(method => method.ToString());
        var implemented = typeof(X509CertificateService)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Select(method => method.ToString());
        Assert.Equal(implemented.Order(), declared.Order());
    }
}
