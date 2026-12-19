using System.Collections.Concurrent;

using Api.Models;

namespace Api.Services;

/// <summary>
/// Stores items in memory; they are lost when the API restarts.
/// </summary>
public sealed class ItemService : IItemService
{
    private readonly ConcurrentDictionary<int, ItemResponse> _items = new();
    private int _lastId;

    /// <summary>
    /// Creates the service with a few starting items.
    /// </summary>
    public ItemService()
    {
        _ = Add("Buy groceries");
        _ = Add("Walk the dog");
        _ = Add("Pay the electricity bill");
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<ItemResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<ItemResponse>>([.. _items.Values.OrderBy(static item => item.Id)]);
    }

    /// <inheritdoc />
    public Task<ItemResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(_items.GetValueOrDefault(id));
    }

    /// <inheritdoc />
    public Task<ItemResponse> CreateAsync(CreateItemRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Add(request.Name));
    }

    private ItemResponse Add(string name)
    {
        int id = Interlocked.Increment(ref _lastId);
        ItemResponse item = new(id, name);
        _items[id] = item;
        return item;
    }
}
