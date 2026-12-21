namespace Api.Email;

/// <summary>
/// How emails are sent, read from the <c>Email</c> configuration section.
/// Development sends over SMTP (Mailpit); every other environment sends through Resend.
/// </summary>
public sealed class EmailOptions
{
    /// <summary>
    /// The configuration section these options are read from.
    /// </summary>
    public const string SectionName = "Email";

    /// <summary>
    /// The sender, for example <c>App &lt;noreply@example.com&gt;</c>.
    /// </summary>
    public string From { get; set; } = "";

    /// <summary>
    /// Sending through Resend's HTTP API, used in production.
    /// </summary>
    public ResendEmailOptions Resend { get; set; } = new();

    /// <summary>
    /// Sending over SMTP, used locally with Mailpit.
    /// </summary>
    public SmtpEmailOptions Smtp { get; set; } = new();
}

/// <summary>
/// Settings for sending through Resend.
/// </summary>
public sealed class ResendEmailOptions
{
    /// <summary>
    /// The Resend API key. Required outside development.
    /// </summary>
    public string ApiKey { get; set; } = "";
}

/// <summary>
/// Settings for sending over SMTP.
/// </summary>
public sealed class SmtpEmailOptions
{
    /// <summary>
    /// The SMTP server's host name. Required in development.
    /// </summary>
    public string Host { get; set; } = "";

    /// <summary>
    /// The SMTP server's port.
    /// </summary>
    public int Port { get; set; } = 25;
}
