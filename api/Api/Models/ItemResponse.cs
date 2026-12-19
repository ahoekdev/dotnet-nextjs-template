namespace Api.Models;

/// <summary>
/// An item returned by the API.
/// </summary>
/// <param name="Name">The item's display name.</param>
public sealed record ItemResponse(string Name);
