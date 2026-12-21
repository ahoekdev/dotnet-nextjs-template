using Microsoft.Extensions.Options;

using Resend;

namespace Api.Email;

/// <summary>
/// Sends emails through Resend's HTTP API. Used in production, where Railway blocks SMTP below the Pro plan.
/// </summary>
/// <param name="resend">The Resend client.</param>
/// <param name="options">The sender address.</param>
public sealed class ResendEmailTransport(IResend resend, IOptions<EmailOptions> options) : IEmailTransport
{
    /// <inheritdoc />
    public async Task SendAsync(OutgoingEmail email, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(email);

        EmailMessage message = new()
        {
            From = options.Value.From,
            Subject = email.Subject,
            TextBody = email.TextBody,
            HtmlBody = email.HtmlBody,
        };
        message.To.Add(email.To);

        _ = await resend.EmailSendAsync(message, cancellationToken).ConfigureAwait(false);
    }
}
