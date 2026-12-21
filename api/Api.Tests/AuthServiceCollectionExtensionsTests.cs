using Api.Auth;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;

namespace Api.Tests;

/// <summary>
/// Tests that production refuses to start without the certificate that encrypts the stored Data Protection keys.
/// </summary>
public sealed class AuthServiceCollectionExtensionsTests
{
    /// <summary>
    /// Production without a certificate throws, naming the missing setting.
    /// </summary>
    [Fact]
    public void ProductionWithoutCertificateRefusesToStart()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () => AddKeyStorage(Environments.Production));

        Assert.Equal("DataProtection:Certificate must be set in production.", exception.Message);
    }

    /// <summary>
    /// Development runs without a certificate, keeping the keys unencrypted in its local database.
    /// </summary>
    [Fact]
    public void DevelopmentWithoutCertificateStarts()
    {
        Assert.Null(Record.Exception(() => AddKeyStorage(Environments.Development)));
    }

    private static void AddKeyStorage(string environment)
    {
        IConfiguration configuration = new ConfigurationBuilder().Build();
        _ = new ServiceCollection().AddKeyStorage(configuration, new HostingEnvironment { EnvironmentName = environment });
    }
}
