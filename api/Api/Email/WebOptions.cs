using System.ComponentModel.DataAnnotations;

namespace Api.Email;

/// <summary>
/// Where the web app runs, read from the <c>Web</c> configuration section. Links in emails point there.
/// </summary>
public sealed class WebOptions
{
    /// <summary>
    /// The configuration section these options are read from.
    /// </summary>
    public const string SectionName = "Web";

    /// <summary>
    /// The web app's address, for example <c>https://app.example.com</c>.
    /// </summary>
    [Required]
    public Uri? BaseUrl { get; set; }
}
