using System.ComponentModel.DataAnnotations;

using Api.Data;

namespace Api.Models;

/// <summary>
/// Payload for creating a new item.
/// </summary>
public sealed record CreateItemRequest
{
    /// <summary>
    /// The item's display name.
    /// </summary>
    [Required, MaxLength(Item.NameMaxLength)]
    public required string Name { get; init; }
}
