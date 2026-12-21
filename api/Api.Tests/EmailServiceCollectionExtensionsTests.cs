using Api.Email;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Options;

namespace Api.Tests;

/// <summary>
/// Tests that the email services pick their transport by environment and refuse to start without its settings.
/// </summary>
public sealed class EmailServiceCollectionExtensionsTests
{
    private const string From = "App <noreply@example.com>";

    /// <summary>
    /// Development needs an SMTP host.
    /// </summary>
    [Fact]
    public void DevelopmentWithoutSmtpHostFailsValidation()
    {
        using ServiceProvider provider = BuildServices(Environments.Development, new() { ["Email:From"] = From });

        OptionsValidationException exception = Assert.Throws<OptionsValidationException>(
            () => provider.GetRequiredService<IOptions<EmailOptions>>().Value);

        Assert.Equal(["Email:Smtp:Host must be set in development."], exception.Failures);
    }

    /// <summary>
    /// Production needs a Resend API key.
    /// </summary>
    [Fact]
    public void ProductionWithoutResendApiKeyFailsValidation()
    {
        using ServiceProvider provider = BuildServices(Environments.Production, new() { ["Email:From"] = From });

        OptionsValidationException exception = Assert.Throws<OptionsValidationException>(
            () => provider.GetRequiredService<IOptions<EmailOptions>>().Value);

        Assert.Equal(["Email:Resend:ApiKey must be set outside development."], exception.Failures);
    }

    /// <summary>
    /// Every environment needs a sender address, even when its transport is configured.
    /// </summary>
    /// <param name="environment">The environment the app runs in.</param>
    /// <param name="transportKey">The setting the environment's transport needs.</param>
    [Theory]
    [InlineData("Development", "Email:Smtp:Host")]
    [InlineData("Production", "Email:Resend:ApiKey")]
    public void MissingFromFailsValidation(string environment, string transportKey)
    {
        using ServiceProvider provider = BuildServices(environment, new() { [transportKey] = "configured" });

        OptionsValidationException exception = Assert.Throws<OptionsValidationException>(
            () => provider.GetRequiredService<IOptions<EmailOptions>>().Value);

        Assert.Equal(["Email:From must be set."], exception.Failures);
    }

    /// <summary>
    /// Development sends over SMTP, to Mailpit.
    /// </summary>
    [Fact]
    public void DevelopmentSendsOverSmtp()
    {
        using ServiceProvider provider = BuildServices(
            Environments.Development,
            new() { ["Email:From"] = From, ["Email:Smtp:Host"] = "localhost" });

        _ = Assert.IsType<SmtpEmailTransport>(provider.GetRequiredService<IEmailTransport>());
    }

    /// <summary>
    /// Every environment except development sends through Resend.
    /// </summary>
    /// <param name="environment">The environment the app runs in.</param>
    [Theory]
    [InlineData("Production")]
    [InlineData("Staging")]
    public void OtherEnvironmentsSendThroughResend(string environment)
    {
        using ServiceProvider provider = BuildServices(
            environment,
            new() { ["Email:From"] = From, ["Email:Resend:ApiKey"] = "re_test" });

        _ = Assert.IsType<ResendEmailTransport>(provider.GetRequiredService<IEmailTransport>());
    }

    private static ServiceProvider BuildServices(string environment, Dictionary<string, string?> settings)
    {
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        ServiceCollection services = new();
        _ = services.AddSingleton(configuration);
        _ = services.AddEmail(new HostingEnvironment { EnvironmentName = environment });
        return services.BuildServiceProvider();
    }
}
