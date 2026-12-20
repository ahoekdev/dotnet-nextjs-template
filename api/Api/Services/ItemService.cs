using Api.Data;
using Api.Models;

using Microsoft.EntityFrameworkCore;

namespace Api.Services;

/// <summary>
/// Stores items in the database.
/// </summary>
/// <param name="dbContext">The database the items are stored in.</param>
public sealed class ItemService(AppDbContext dbContext) : IItemService
{
    /// <inheritdoc />
    public async Task<ItemPageResponse> GetPageAsync(Guid? after, int limit, CancellationToken cancellationToken)
    {
        IQueryable<Item> query = dbContext.Items;

        if (after is Guid cursor)
        {
            query = query.Where(item => item.Id.CompareTo(cursor) > 0);
        }

        // One extra row tells whether there is a next page
        List<ItemResponse> items = await query
            .OrderBy(static item => item.Id)
            .Take(limit + 1)
            .Select(static item => new ItemResponse(item.Id, item.Name))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        bool hasMore = items.Count > limit;

        if (hasMore)
        {
            items.RemoveAt(limit);
        }

        return new ItemPageResponse(items, hasMore ? items[^1].Id : null);
    }

    /// <inheritdoc />
    public Task<ItemResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.Items
            .Where(item => item.Id == id)
            .Select(static item => new ItemResponse(item.Id, item.Name))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ItemResponse> CreateAsync(CreateItemRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        Item item = new() { Name = request.Name };
        _ = dbContext.Items.Add(item);
        _ = await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new ItemResponse(item.Id, item.Name);
    }
}
