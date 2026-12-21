using Api.Data;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Npgsql;

using Respawn;

using Testcontainers.PostgreSql;

namespace Api.Tests;

/// <summary>
/// Runs the API in memory against a throwaway Postgres database with every migration applied.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    // Same major version as compose.yaml and production
    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:18").Build();

    private Respawner? _respawner;

    /// <summary>
    /// Starts the database and applies the migrations.
    /// </summary>
    /// <returns>A task that completes when the database is ready.</returns>
    public async ValueTask InitializeAsync()
    {
        await _database.StartAsync().ConfigureAwait(false);

        using IServiceScope scope = Services.CreateScope();
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await dbContext.Database.MigrateAsync().ConfigureAwait(false);

        // Reads the migrated schema once, so every later reset knows all tables and their foreign keys
        using NpgsqlConnection connection = await OpenConnectionAsync().ConfigureAwait(false);
        _respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            // The API keeps its Data Protection keys in memory; deleting them under it breaks tokens
            TablesToIgnore = ["__EFMigrationsHistory", "data_protection_keys"],
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the data in every table, so each test starts from an empty database.
    /// </summary>
    /// <returns>A task that completes when the data is deleted.</returns>
    public async Task ResetDatabaseAsync()
    {
        if (_respawner is null)
        {
            throw new InvalidOperationException("The database isn't started yet.");
        }

        using NpgsqlConnection connection = await OpenConnectionAsync().ConfigureAwait(false);
        await _respawner.ResetAsync(connection).ConfigureAwait(false);
    }

    private async Task<NpgsqlConnection> OpenConnectionAsync()
    {
        NpgsqlConnection connection = new(_database.GetConnectionString());
        await connection.OpenAsync().ConfigureAwait(false);
        return connection;
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync().ConfigureAwait(false);
        await _database.DisposeAsync().ConfigureAwait(false);
    }

    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.UseSetting("ConnectionStrings:Default", _database.GetConnectionString());
    }
}
