using ClinicApp.Models;
using SQLite;
using System.Security.Cryptography;
using System.Text;

namespace ClinicApp.Services;

public class AuthService
{
    private readonly DatabaseService _databaseService;
    private UserAccount? _currentUser;

    public AuthService(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public UserAccount? CurrentUser => _currentUser;

    public async Task<UserAccount?> LoginAsync(string username, string password, bool rememberPassword)
    {
        var db = await _databaseService.GetConnectionAsync();
        var hashed = HashPassword(password);
        var user = await db.Table<UserAccount>().FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == hashed);
        if (user != null)
        {
            user.RememberPassword = rememberPassword;
            await db.UpdateAsync(user);
            _currentUser = user;
        }
        return user;
    }

    public async Task<bool> RegisterAsync(UserAccount account, string rawPassword)
    {
        var db = await _databaseService.GetConnectionAsync();
        var existing = await db.Table<UserAccount>().FirstOrDefaultAsync(u => u.Username == account.Username || u.Email == account.Email);
        if (existing != null)
        {
            return false;
        }

        account.PasswordHash = HashPassword(rawPassword);
        await db.InsertAsync(account);
        _currentUser = account;
        return true;
    }

    public void Logout()
    {
        _currentUser = null;
    }

    private static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
