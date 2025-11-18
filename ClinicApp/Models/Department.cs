namespace ClinicApp.Models;

public class Department : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
}
