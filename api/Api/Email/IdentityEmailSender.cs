using System.Net;
using System.Text.Encodings.Web;

using Api.Data;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace Api.Email;

/// <summary>
/// Writes the emails Identity sends, with links that point at the web app instead of the API.
/// </summary>
/// <param name="transport">Delivers the written emails.</param>
/// <param name="webOptions">Where the web app runs.</param>
public sealed class IdentityEmailSender(IEmailTransport transport, IOptions<WebOptions> webOptions) : IEmailSender<User>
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

        return SendAsync(
            email,
            "Confirm your email address",
            "Confirm your email address by opening this link:",
            "Confirm your email address",
            link,
            "If you didn't create an account, you can ignore this email.");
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

        return SendAsync(
            email,
            "Reset your password",
            "Choose a new password by opening this link:",
            "Choose a new password",
            link,
            "If you didn't ask to reset your password, you can ignore this email.");
    }

    /// <summary>
    /// Sends a ready-made reset link. Identity's API endpoints send a code instead, so this isn't used by them.
    /// </summary>
    /// <param name="user">The user who forgot their password.</param>
    /// <param name="email">The user's address.</param>
    /// <param name="resetLink">The HTML-encoded reset link.</param>
    /// <returns>A task that completes when the email is sent.</returns>
    public Task SendPasswordResetLinkAsync(User user, string email, string resetLink)
    {
        return SendAsync(
            email,
            "Reset your password",
            "Choose a new password by opening this link:",
            "Choose a new password",
            WebUtility.HtmlDecode(resetLink),
            "If you didn't ask to reset your password, you can ignore this email.");
    }

    private string WebUrl(string path)
    {
        Uri baseUrl = webOptions.Value.BaseUrl
            ?? throw new InvalidOperationException("Web:BaseUrl isn't configured.");
        return new Uri(baseUrl, path).ToString();
    }

    private Task SendAsync(string to, string subject, string intro, string linkText, string link, string footer)
    {
        HtmlEncoder html = HtmlEncoder.Default;
        string textBody = $"{intro}\n\n{link}\n\n{footer}\n";
        string htmlBody =
            $"<p>{html.Encode(intro)}</p>" +
            $"<p><a href=\"{html.Encode(link)}\">{html.Encode(linkText)}</a></p>" +
            $"<p>{html.Encode(footer)}</p>";

        return transport.SendAsync(new OutgoingEmail(to, subject, textBody, htmlBody), CancellationToken.None);
    }
}
