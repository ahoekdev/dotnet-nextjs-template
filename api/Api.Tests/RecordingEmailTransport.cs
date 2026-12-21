using System.Collections.Concurrent;

using Api.Email;

namespace Api.Tests;

/// <summary>
/// Keeps the emails the API sends, so tests can read the links in them.
/// </summary>
public sealed class RecordingEmailTransport : IEmailTransport
{
    private readonly ConcurrentQueue<OutgoingEmail> _emails = new();

    /// <summary>
    /// Every email sent since the last <see cref="Clear"/>, oldest first.
    /// </summary>
    public IReadOnlyList<OutgoingEmail> Sent => [.. _emails];

    /// <inheritdoc />
    public Task SendAsync(OutgoingEmail email, CancellationToken cancellationToken)
    {
        _emails.Enqueue(email);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Forgets all sent emails.
    /// </summary>
    public void Clear()
    {
        _emails.Clear();
    }
}
