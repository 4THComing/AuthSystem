using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AuthSystem.Models;

namespace AuthSystem.Services;

/// <summary>
/// Handles authentication and user management logic
/// </summary>
public class AuthService
{
    private readonly List<User> _users = new();
    private User? _currentUser;

    private const string FilePath = "users.json";

    public bool IsLoggedIn => _currentUser != null;

    // Constructor loads users from file
    public AuthService()
    {
        LoadUsers();
    }

    // Register a new user
    public bool Register(string username, string password)
    {
        if (_users.Any(u => u.Username == username))
            return false;

        _users.Add(new User
        {
            Username = username,
            PasswordHash = Hash(password)
        });

        SaveUsers();
        return true;
    }

    // Login existing user
    public bool Login(string username, string password)
    {
        var hash = Hash(password);

        _currentUser = _users
            .FirstOrDefault(u =>
                u.Username == username &&
                u.PasswordHash == hash);

        return _currentUser != null;
    }

    // Logout current user
    public void Logout()
    {
        _currentUser = null;
    }

    // Save users to JSON file
    private void SaveUsers()
    {
        var json = JsonSerializer.Serialize(_users, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(FilePath, json);
    }

    // Load users from JSON file
    private void LoadUsers()
    {
        if (!File.Exists(FilePath))
            return;

        var json = File.ReadAllText(FilePath);
        var users = JsonSerializer.Deserialize<List<User>>(json);

        if (users != null)
            _users.AddRange(users);
    }

    // Hash password using SHA256
    private static string Hash(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}
