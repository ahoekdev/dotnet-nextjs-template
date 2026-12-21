namespace Api.Email;

/// <summary>
/// Delivers an email that's already written. The only part that differs between production and development.
/// </summary>
public interface IEmailTransport
{
    /// <summary>
    /// Sends the email.
    /// </summary>
    /// <param name="email">The email to send.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when the email is handed over.</returns>
    Task SendAsync(OutgoingEmail email, CancellationToken cancellationToken);
}
