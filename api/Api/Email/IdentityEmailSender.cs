using System.Net;

using Api.Data;
using Api.Email.Templates;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace Api.Email;

/// <summary>
/// Writes the emails Identity sends, with links that point at the web app instead of the API.
/// </summary>
/// <param name="transport">Delivers the written emails.</param>
/// <param name="renderer">Renders the HTML bodies from the templates in <c>Email/Templates</c>.</param>
/// <param name="webOptions">Where the web app runs.</param>
public sealed class IdentityEmailSender(IEmailTransport transport, EmailRenderer renderer, IOptions<WebOptions> webOptions)
    : IEmailSender<User>
{
    /// <summary>
    /// Sends the link that confirms an email address.
    /// </summary>
    /// <param name="user">The user whose address is confirmed.</param>
    /// <param name="email">The address to confirm.</param>
    /// <param name="confirmationLink">
    /// Identity's HTML-encoded link to the API's <c>confirmEmail</c> endpoint. Only its query string is kept.
    /// </param>
    /// <returns>A task that completes when the email is sent.</returns>
    public Task SendConfirmationLinkAsync(User user, string email, string confirmationLink)
    {
        // Keep userId, code and changedEmail; point them at the web app's page, which calls the API
        Uri apiLink = new(WebUtility.HtmlDecode(confirmationLink));
        string link = WebUrl("confirm-email") + apiLink.Query;

        return SendAsync<ConfirmEmail>(
            email,
            "Confirm your email address",
            link,
            $"Confirm your email address by opening this link:\n\n{link}\n\n" +
            "If you didn't create an account, you can ignore this email.\n");
    }

    /// <summary>
    /// Sends the link that resets a password.
    /// </summary>
    /// <param name="user">The user who forgot their password.</param>
    /// <param name="email">The user's address.</param>
    /// <param name="resetCode">Identity's HTML-encoded reset code.</param>
    /// <returns>A task that completes when the email is sent.</returns>
    public Task SendPasswordResetCodeAsync(User user, string email, string resetCode)
    {
        string link = QueryHelpers.AddQueryString(WebUrl("reset-password"), new Dictionary<string, string?>
        {
            ["email"] = email,
            ["code"] = WebUtility.HtmlDecode(resetCode),
        });

        return SendAsync<ResetPassword>(
            email,
            "Reset your password",
            link,
            $"Choose a new password by opening this link:\n\n{link}\n\n" +
            "If you didn't ask to reset your password, you can ignore this email.\n");
    }

    /// <summary>
    /// Not supported: only Identity's Razor Pages UI sends reset links, and its pages don't exist in this app.
    /// The API endpoints send a code instead, through <see cref="SendPasswordResetCodeAsync"/>.
    /// </summary>
    /// <param name="user">The user who forgot their password.</param>
    /// <param name="email">The user's address.</param>
    /// <param name="resetLink">A link to Identity's reset page.</param>
    /// <returns>Never returns.</returns>
    /// <exception cref="NotSupportedException">Always.</exception>
    public Task SendPasswordResetLinkAsync(User user, string email, string resetLink)
    {
        throw new NotSupportedException(
            "This app sends password reset codes to the web app, not links to Identity's Razor Pages UI.");
    }

    private string WebUrl(string path)
    {
        Uri baseUrl = webOptions.Value.BaseUrl
            ?? throw new InvalidOperationException("Web:BaseUrl isn't configured.");
        return new Uri(baseUrl, path).ToString();
    }

    // The HTML body comes from the Razor template; the plain-text body is written here, since Razor encodes for HTML
    private async Task SendAsync<TTemplate>(string to, string subject, string link, string textBody)
        where TTemplate : IComponent
    {
        string htmlBody = await renderer
            .RenderAsync<TTemplate>(new() { ["Link"] = link })
            .ConfigureAwait(false);

        await transport
            .SendAsync(new OutgoingEmail(to, subject, textBody, htmlBody), CancellationToken.None)
            .ConfigureAwait(false);
    }
}
