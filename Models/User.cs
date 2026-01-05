namespace AuthSystem.Models;

/// <summary>
/// Represents a user in the authentication system.
/// </summary>

public class User
{
    // Unique identifier for the user
    public Guid Id { get; set;} = Guid.NewGuid();
    // Username of the user
    public string Username { get; set; } = string.Empty;
    // Hashed password of the user
    public string PasswordHash { get; set; } = string.Empty;
}
