namespace Api.Email;

/// <summary>
/// An email ready to be sent.
/// </summary>
/// <param name="To">The recipient's address.</param>
/// <param name="Subject">The subject line.</param>
/// <param name="TextBody">The plain-text body.</param>
/// <param name="HtmlBody">The HTML body.</param>
public sealed record OutgoingEmail(string To, string Subject, string TextBody, string HtmlBody);
