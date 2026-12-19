using Microsoft.EntityFrameworkCore;

namespace Api.Data;

/// <summary>
/// The application's database.
/// </summary>
/// <param name="options">Configures the database connection.</param>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>
    /// The stored items.
    /// </summary>
    public DbSet<Item> Items => Set<Item>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        _ = modelBuilder.Entity<Item>()
            .Property(static item => item.Name)
            .HasMaxLength(Item.NameMaxLength);
    }
}
