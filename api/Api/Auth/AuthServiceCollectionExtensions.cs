using System.Security.Cryptography.X509Certificates;

using Api.Data;

using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;

namespace Api.Auth;

/// <summary>
/// Registers the authentication services.
/// </summary>
public static class AuthServiceCollectionExtensions
{
    /// <summary>
    /// Registers Identity with bearer tokens: confirmed email required to sign in, passwords of at least
    /// 12 characters, and access tokens valid for 15 minutes.
    /// </summary>
    /// <param name="services">The services to add to.</param>
    /// <returns>The same services, for chaining.</returns>
    public static IServiceCollection AddAuth(this IServiceCollection services)
    {
        _ = services.AddAuthorization();
        _ = services
            .AddIdentityApiEndpoints<User>(static options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
                options.User.RequireUniqueEmail = true;
                // Length only, no composition rules (NIST SP 800-63B)
                options.Password.RequiredLength = 12;
                options.Password.RequiredUniqueChars = 1;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddEntityFrameworkStores<AppDbContext>();
        // Short-lived access tokens limit how long a copy stays usable after sign-out; refresh tokens keep the 14-day default
        _ = services.Configure<BearerTokenOptions>(
            IdentityConstants.BearerScheme,
            static options => options.BearerTokenExpiration = TimeSpan.FromMinutes(15));

        return services;
    }

    /// <summary>
    /// Stores the keys that encrypt tokens and email codes in Postgres, so redeploys don't sign everyone out.
    /// When <c>DataProtection:Certificate</c> is set, the stored keys are encrypted with it; production refuses
    /// to start without it.
    /// </summary>
    /// <param name="services">The services to add to.</param>
    /// <param name="configuration">The configuration to read the certificate from.</param>
    /// <param name="environment">The environment the app runs in.</param>
    /// <returns>The same services, for chaining.</returns>
    public static IServiceCollection AddKeyStorage(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(environment);

        IDataProtectionBuilder dataProtection = services.AddDataProtection().PersistKeysToDbContext<AppDbContext>();
        string? certificate = configuration["DataProtection:Certificate"];
        if (!string.IsNullOrEmpty(certificate))
        {
            // Encrypts the stored keys, so a leaked database or backup can't be used to forge tokens
            X509Certificate2 keyCertificate = X509CertificateLoader.LoadPkcs12(
                Convert.FromBase64String(certificate),
                configuration["DataProtection:CertificatePassword"]);
            _ = dataProtection.ProtectKeysWithCertificate(keyCertificate).UnprotectKeysWithAnyCertificate(keyCertificate);
        }
        else if (environment.IsProduction())
        {
            throw new InvalidOperationException("DataProtection:Certificate must be set in production.");
        }

        return services;
    }
}
