namespace Api.Models;

/// <summary>
/// An item returned by the API.
/// </summary>
/// <param name="Id">The item's identifier.</param>
/// <param name="Name">The item's display name.</param>
public sealed record ItemResponse(Guid Id, string Name);
