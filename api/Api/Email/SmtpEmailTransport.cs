using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;

using Microsoft.Extensions.Options;

using MimeKit;

namespace Api.Email;

/// <summary>
/// Sends emails over SMTP without authentication. Used locally with Mailpit.
/// </summary>
/// <param name="options">The SMTP server and sender address.</param>
public sealed class SmtpEmailTransport(IOptions<EmailOptions> options) : IEmailTransport
{
    /// <inheritdoc />
    public async Task SendAsync(OutgoingEmail email, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(email);

        EmailOptions settings = options.Value;

        using MimeMessage message = new();
        message.From.Add(MailboxAddress.Parse(settings.From));
        message.To.Add(MailboxAddress.Parse(email.To));
        message.Subject = email.Subject;
        message.Body = new BodyBuilder { TextBody = email.TextBody, HtmlBody = email.HtmlBody }.ToMessageBody();

        using SmtpClient client = new();
        await client.ConnectAsync(settings.Smtp.Host, settings.Smtp.Port, SecureSocketOptions.Auto, cancellationToken)
            .ConfigureAwait(false);
        _ = await client.SendAsync(message, cancellationToken).ConfigureAwait(false);
        await client.DisconnectAsync(quit: true, cancellationToken).ConfigureAwait(false);
    }
}
