using Api.Models;

namespace Api.Services;

/// <summary>
/// Serves a fixed, in-memory list of items.
/// </summary>
public sealed class ItemService : IItemService
{
    private static readonly ItemResponse[] Items = [new("Item 1"), new("Item 2"), new("Item 3")];

    /// <inheritdoc />
    public Task<IReadOnlyList<ItemResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<ItemResponse>>(Items);
    }
}
