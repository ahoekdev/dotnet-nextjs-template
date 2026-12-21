using Microsoft.AspNetCore.Identity;

namespace Api.Data;

/// <summary>
/// A person with an account.
/// </summary>
public sealed class User : IdentityUser<Guid>
{
    /// <summary>
    /// Creates a user with a random (version 4) identifier. Unlike a version 7 identifier,
    /// it doesn't reveal when the account was created, and it appears in confirmation links.
    /// </summary>
    public User()
    {
        Id = Guid.NewGuid();
    }
}
