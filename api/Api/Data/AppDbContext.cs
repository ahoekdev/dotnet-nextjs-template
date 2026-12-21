using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

/// <summary>
/// The application's database, including the Identity tables and the Data Protection keys.
/// </summary>
/// <param name="options">Configures the database connection.</param>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options), IDataProtectionKeyContext
{
    /// <summary>
    /// The stored items.
    /// </summary>
    public DbSet<Item> Items => Set<Item>();

    /// <summary>
    /// The keys that encrypt tokens and email codes, so they survive redeploys.
    /// </summary>
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        base.OnModelCreating(builder);

        // Plain names instead of Identity's AspNet* tables
        _ = builder.Entity<User>().ToTable("users");
        _ = builder.Entity<IdentityRole<Guid>>().ToTable("roles");
        _ = builder.Entity<IdentityUserRole<Guid>>().ToTable("user_roles");
        _ = builder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims");
        _ = builder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins");
        _ = builder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens");
        _ = builder.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims");

        _ = builder.Entity<Item>()
            .Property(static item => item.Name)
            .HasMaxLength(Item.NameMaxLength);
    }
}
