using System.ComponentModel.DataAnnotations;

namespace Api.Models;

/// <summary>
/// Payload for creating a new item.
/// </summary>
public sealed record CreateItemRequest
{
    /// <summary>
    /// The item's display name.
    /// </summary>
    [Required, MaxLength(200)]
    public required string Name { get; init; }
}
