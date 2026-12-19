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

    /// <summary>
    /// Gets an item by its identifier.
    /// </summary>
    /// <param name="id">The item's identifier.</param>
    /// <param name="cancellationToken">Cancels the operation when the request is aborted.</param>
    /// <returns>The item.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ItemResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ItemResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        ItemResponse? item = await itemService.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return item is null ? (ActionResult<ItemResponse>)NotFound() : (ActionResult<ItemResponse>)item;
    }

    /// <summary>
    /// Creates a new item.
    /// </summary>
    /// <param name="request">The item to create.</param>
    /// <param name="cancellationToken">Cancels the operation when the request is aborted.</param>
    /// <returns>The created item.</returns>
    [HttpPost]
    [ProducesResponseType<ItemResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ItemResponse>> Create(CreateItemRequest request, CancellationToken cancellationToken)
    {
        ItemResponse item = await itemService.CreateAsync(request, cancellationToken).ConfigureAwait(false);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }
}
