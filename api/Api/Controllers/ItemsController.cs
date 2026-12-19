using Api.Models;
using Api.Services;

using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>
/// Returns a list of items.
/// </summary>
/// <param name="itemService">Provides the items.</param>
[ApiController]
[Route("api/[controller]")]
public sealed class ItemsController(IItemService itemService) : ControllerBase
{
    /// <summary>
    /// Gets all items.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation when the request is aborted.</param>
    /// <returns>All items.</returns>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ItemResponse>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<ItemResponse>> Get(CancellationToken cancellationToken)
    {
        return itemService.GetAllAsync(cancellationToken);
    }
}
