using SQLite;

namespace ClinicApp.Models;

public class UserAccount : BaseEntity
{
    [Unique]
    public string Username { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public bool RememberPassword { get; set; }
}
