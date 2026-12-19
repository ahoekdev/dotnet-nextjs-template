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

    /// <summary>
    /// Gets an item by its identifier.
    /// </summary>
    /// <param name="id">The item's identifier.</param>
    /// <param name="cancellationToken">Cancels the operation when the request is aborted.</param>
    /// <returns>The item, or <see langword="null"/> if it does not exist.</returns>
    Task<ItemResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a new item.
    /// </summary>
    /// <param name="request">The item to create.</param>
    /// <param name="cancellationToken">Cancels the operation when the request is aborted.</param>
    /// <returns>The created item.</returns>
    Task<ItemResponse> CreateAsync(CreateItemRequest request, CancellationToken cancellationToken);
}
