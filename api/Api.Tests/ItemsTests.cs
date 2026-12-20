using System.Net;
using System.Text;

using Api.Data;
using Api.Models;

using Microsoft.Extensions.DependencyInjection;

namespace Api.Tests;

/// <summary>
/// Tests the items endpoints against a real database.
/// </summary>
/// <param name="factory">Runs the API and its database.</param>
public sealed class ItemsTests(ApiFactory factory) : IClassFixture<ApiFactory>, IAsyncLifetime
{
    private readonly HttpClient _client = factory.CreateClient();

    // Cancelled when the test run is aborted or a test times out
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    /// <inheritdoc />
    public ValueTask InitializeAsync()
    {
        return new ValueTask(factory.ResetDatabaseAsync());
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        _client.Dispose();
        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// A created item is returned with its location, and can be fetched from there.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task CreateReturnsItemThatCanBeFetched()
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            new Uri("/api/items", UriKind.Relative),
            new CreateItemRequest { Name = "Apple" },
            Cancellation);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        ItemResponse? created = await response.Content.ReadFromJsonAsync<ItemResponse>(Cancellation);
        Assert.NotNull(created);
        Assert.Equal("Apple", created.Name);
        Assert.NotNull(response.Headers.Location);
        Assert.Equal($"/api/items/{created.Id}", response.Headers.Location.AbsolutePath);

        ItemResponse? fetched = await _client.GetFromJsonAsync<ItemResponse>(response.Headers.Location, Cancellation);
        Assert.Equal(created, fetched);
    }

    /// <summary>
    /// An empty name is rejected.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task CreateRejectsEmptyName()
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            new Uri("/api/items", UriKind.Relative),
            new CreateItemRequest { Name = "" },
            Cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// An identifier that doesn't exist returns 404.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task GetByIdReturnsNotFoundForUnknownId()
    {
        using HttpResponseMessage response = await _client.GetAsync(
            new Uri($"/api/items/{Guid.CreateVersion7()}", UriKind.Relative),
            Cancellation);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>
    /// Following <c>nextCursor</c> returns every item exactly once, and the last page has no cursor.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task GetPagesThroughAllItems()
    {
        foreach (string name in new[] { "Apple", "Banana", "Cherry" })
        {
            using HttpResponseMessage created = await _client.PostAsJsonAsync(
                new Uri("/api/items", UriKind.Relative),
                new CreateItemRequest { Name = name },
                Cancellation);
            _ = created.EnsureSuccessStatusCode();
        }

        ItemPageResponse? first = await _client.GetFromJsonAsync<ItemPageResponse>(
            new Uri("/api/items?limit=2", UriKind.Relative),
            Cancellation);
        Assert.NotNull(first);
        Assert.Equal(2, first.Items.Count);
        Guid cursor = Assert.NotNull(first.NextCursor);

        ItemPageResponse? second = await _client.GetFromJsonAsync<ItemPageResponse>(
            new Uri($"/api/items?limit=2&after={cursor}", UriKind.Relative),
            Cancellation);
        Assert.NotNull(second);
        _ = Assert.Single(second.Items);
        Assert.Null(second.NextCursor);

        Assert.Equal(
            ["Apple", "Banana", "Cherry"],
            first.Items.Concat(second.Items).Select(static item => item.Name).Order());
    }

    /// <summary>
    /// A page size outside 1 to 100 is rejected.
    /// </summary>
    /// <param name="limit">The page size to request.</param>
    /// <returns>A task that completes when the test is done.</returns>
    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task GetRejectsLimitOutOfRange(int limit)
    {
        using HttpResponseMessage response = await _client.GetAsync(
            new Uri($"/api/items?limit={limit}", UriKind.Relative),
            Cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// A name of exactly the maximum length is accepted.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task CreateAcceptsNameAtMaxLength()
    {
        string name = new('a', Item.NameMaxLength);

        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            new Uri("/api/items", UriKind.Relative),
            new CreateItemRequest { Name = name },
            Cancellation);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        ItemResponse? created = await response.Content.ReadFromJsonAsync<ItemResponse>(Cancellation);
        Assert.Equal(name, created?.Name);
    }

    /// <summary>
    /// A name one character over the maximum length is rejected.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task CreateRejectsNameOverMaxLength()
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            new Uri("/api/items", UriKind.Relative),
            new CreateItemRequest { Name = new string('a', Item.NameMaxLength + 1) },
            Cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// Bodies that the strict JSON settings reject: no name, a name with the wrong casing, and a duplicated name.
    /// </summary>
    /// <param name="json">The request body.</param>
    /// <returns>A task that completes when the test is done.</returns>
    [Theory]
    [InlineData(/*lang=json*/ """{}""")]
    [InlineData(/*lang=json*/ """{"Name":"Apple"}""")]
    [InlineData(/*lang=json*/ """{"name":"Apple","name":"Banana"}""")]
    public async Task CreateRejectsInvalidJson(string json)
    {
        using StringContent content = new(json, Encoding.UTF8, "application/json");
        using HttpResponseMessage response = await _client.PostAsync(
            new Uri("/api/items", UriKind.Relative),
            content,
            Cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// An identifier that isn't a GUID doesn't match the route.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task GetByIdReturnsNotFoundForNonGuidId()
    {
        using HttpResponseMessage response = await _client.GetAsync(
            new Uri("/api/items/abc", UriKind.Relative),
            Cancellation);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>
    /// An empty database returns an empty page without a cursor.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task GetReturnsEmptyPageWithoutCursorWhenThereAreNoItems()
    {
        ItemPageResponse? page = await _client.GetFromJsonAsync<ItemPageResponse>(
            new Uri("/api/items", UriKind.Relative),
            Cancellation);

        Assert.NotNull(page);
        Assert.Empty(page.Items);
        Assert.Null(page.NextCursor);
    }

    /// <summary>
    /// When the items exactly fill the page, there is no next page.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task GetReturnsNoCursorWhenItemsExactlyFillThePage()
    {
        await SeedItemsAsync(2);

        ItemPageResponse? page = await _client.GetFromJsonAsync<ItemPageResponse>(
            new Uri("/api/items?limit=2", UriKind.Relative),
            Cancellation);

        Assert.NotNull(page);
        Assert.Equal(2, page.Items.Count);
        Assert.Null(page.NextCursor);
    }

    /// <summary>
    /// Without <c>limit</c>, a page holds 50 items.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task GetUsesPageSizeOf50ByDefault()
    {
        await SeedItemsAsync(51);

        ItemPageResponse? page = await _client.GetFromJsonAsync<ItemPageResponse>(
            new Uri("/api/items", UriKind.Relative),
            Cancellation);

        Assert.NotNull(page);
        Assert.Equal(50, page.Items.Count);
        _ = Assert.NotNull(page.NextCursor);
    }

    /// <summary>
    /// The smallest and largest allowed page sizes are accepted and fill the page.
    /// </summary>
    /// <param name="limit">The page size to request.</param>
    /// <returns>A task that completes when the test is done.</returns>
    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public async Task GetAcceptsLimitAtRangeBoundaries(int limit)
    {
        await SeedItemsAsync(limit + 1);

        ItemPageResponse? page = await _client.GetFromJsonAsync<ItemPageResponse>(
            new Uri($"/api/items?limit={limit}", UriKind.Relative),
            Cancellation);

        Assert.NotNull(page);
        Assert.Equal(limit, page.Items.Count);
        _ = Assert.NotNull(page.NextCursor);
    }

    /// <summary>
    /// A cursor that isn't a GUID is rejected.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task GetRejectsNonGuidCursor()
    {
        using HttpResponseMessage response = await _client.GetAsync(
            new Uri("/api/items?after=abc", UriKind.Relative),
            Cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// Pages are in ascending identifier order, and the next page holds only identifiers after the cursor.
    /// </summary>
    /// <remarks>
    /// Postgres orders <c>uuid</c> by its bytes, which matches comparing the lowercase strings,
    /// not <see cref="Guid.CompareTo(Guid)"/>.
    /// </remarks>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task GetOrdersByIdAndContinuesAfterCursor()
    {
        await SeedItemsAsync(6);

        ItemPageResponse? first = await _client.GetFromJsonAsync<ItemPageResponse>(
            new Uri("/api/items?limit=3", UriKind.Relative),
            Cancellation);
        Assert.NotNull(first);
        string cursor = Assert.NotNull(first.NextCursor).ToString();
        Assert.Equal(first.Items[^1].Id.ToString(), cursor);

        ItemPageResponse? second = await _client.GetFromJsonAsync<ItemPageResponse>(
            new Uri($"/api/items?limit=3&after={cursor}", UriKind.Relative),
            Cancellation);
        Assert.NotNull(second);

        List<string> ids = [.. first.Items.Concat(second.Items).Select(static item => item.Id.ToString())];
        Assert.Equal(6, ids.Count);
        Assert.Equal(ids.Order(StringComparer.Ordinal), ids);
        Assert.All(second.Items, item => Assert.True(
            string.CompareOrdinal(item.Id.ToString(), cursor) > 0,
            $"{item.Id} isn't after the cursor {cursor}."));
    }

    private async Task SeedItemsAsync(int count)
    {
        using IServiceScope scope = factory.Services.CreateScope();
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        dbContext.Items.AddRange(Enumerable.Range(1, count).Select(static number => new Item { Name = $"Item {number}" }));
        _ = await dbContext.SaveChangesAsync(Cancellation).ConfigureAwait(false);
    }
}
