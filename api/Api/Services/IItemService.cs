using Api.Models;

namespace Api.Services;

/// <summary>
/// Provides access to items.
/// </summary>
public interface IItemService
{
    /// <summary>
    /// Gets all items.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation when the request is aborted.</param>
    /// <returns>All items.</returns>
    Task<IReadOnlyList<ItemResponse>> GetAllAsync(CancellationToken cancellationToken);
}
