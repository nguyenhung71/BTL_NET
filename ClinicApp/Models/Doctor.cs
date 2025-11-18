using SQLite;

namespace ClinicApp.Models;

public class Doctor : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    [Indexed]
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string AcademicRank { get; set; } = "Bác sĩ"; // Tiến sĩ, Thạc sĩ, Phó tiến sĩ, Giáo sư, Phó giáo sư
    public string Status { get; set; } = "Đang làm"; // Đang làm, Đã nghỉ
    public decimal ExamPrice { get; set; }
}
