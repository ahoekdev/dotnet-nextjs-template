using Api.Data;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

using Resend;

namespace Api.Email;

/// <summary>
/// Registers the email services.
/// </summary>
public static class EmailServiceCollectionExtensions
{
    /// <summary>
    /// Registers Identity's email sender. Development sends over SMTP (Mailpit); every other environment
    /// sends through Resend. The app refuses to start when the chosen way is missing its settings.
    /// </summary>
    /// <param name="services">The services to add to.</param>
    /// <param name="environment">The environment the app runs in.</param>
    /// <returns>The same services, for chaining.</returns>
    public static IServiceCollection AddEmail(this IServiceCollection services, IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(environment);

        _ = services.AddOptions<WebOptions>()
            .BindConfiguration(WebOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        _ = services.AddTransient<IEmailSender<User>, IdentityEmailSender>();
        _ = services.AddTransient<EmailRenderer>();

        OptionsBuilder<EmailOptions> email = services.AddOptions<EmailOptions>()
            .BindConfiguration(EmailOptions.SectionName)
            .Validate(static options => !string.IsNullOrEmpty(options.From), "Email:From must be set.");

        if (environment.IsDevelopment())
        {
            _ = email
                .Validate(static options => !string.IsNullOrEmpty(options.Smtp.Host), "Email:Smtp:Host must be set in development.")
                .ValidateOnStart();
            _ = services.AddTransient<IEmailTransport, SmtpEmailTransport>();
        }
        else
        {
            _ = email
                .Validate(static options => !string.IsNullOrEmpty(options.Resend.ApiKey), "Email:Resend:ApiKey must be set outside development.")
                .ValidateOnStart();
            _ = services.AddHttpClient<ResendClient>();
            _ = services.AddOptions<ResendClientOptions>()
                .Configure<IOptions<EmailOptions>>(static (resend, email) => resend.ApiToken = email.Value.Resend.ApiKey);
            _ = services.AddTransient<IResend, ResendClient>();
            _ = services.AddTransient<IEmailTransport, ResendEmailTransport>();
        }

        return services;
    }
}
