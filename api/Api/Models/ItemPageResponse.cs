namespace Api.Models;

/// <summary>
/// A page of items returned by the API.
/// </summary>
/// <param name="Items">The items on this page, ordered by identifier.</param>
/// <param name="NextCursor">
/// Pass as <c>after</c> to get the next page, or <see langword="null"/> if this is the last page.
/// </param>
public sealed record ItemPageResponse(IReadOnlyList<ItemResponse> Items, Guid? NextCursor);
