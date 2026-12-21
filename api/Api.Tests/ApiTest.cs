namespace Api.Tests;

/// <summary>
/// Base class for tests against the running API. Each test starts with an empty database and no sent emails.
/// </summary>
/// <param name="factory">Runs the API and its database.</param>
public abstract class ApiTest(ApiFactory factory) : IClassFixture<ApiFactory>, IAsyncLifetime
{
    /// <summary>
    /// Runs the API and its database.
    /// </summary>
    protected ApiFactory Factory { get; } = factory;

    /// <summary>
    /// Sends requests to the API.
    /// </summary>
    protected HttpClient Client { get; } = factory.CreateClient();

    /// <summary>
    /// Cancelled when the test run is aborted or a test times out.
    /// </summary>
    protected static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    /// <inheritdoc />
    public ValueTask InitializeAsync()
    {
        return new ValueTask(Factory.ResetAsync());
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        Client.Dispose();
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }
}
