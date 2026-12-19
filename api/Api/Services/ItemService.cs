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
    public async Task<IReadOnlyList<ItemResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Items
            .OrderBy(static item => item.Id)
            .Select(static item => new ItemResponse(item.Id, item.Name))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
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
