using SQLite;

namespace ClinicApp.Models;

public class Appointment : BaseEntity
{
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime Date { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Status { get; set; } = "Đã đặt"; // Đã đặt, Đã khám, Hủy

    [Ignore]
    public string? PatientName { get; set; }

    [Ignore]
    public string? DoctorName { get; set; }

    [Ignore]
    public string? PatientPhone { get; set; }

    [Ignore]
    public string? DoctorPhone { get; set; }
}
