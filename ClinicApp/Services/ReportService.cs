using ClinicApp.Models;

namespace ClinicApp.Services;

public class ReportService
{
    private readonly DatabaseService _databaseService;

    public ReportService(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task<(int doctorCount, int patientCount, decimal revenue)> GetDashboardAsync()
    {
        var db = await _databaseService.GetConnectionAsync();
        var doctorCount = await db.Table<Doctor>().CountAsync();
        var patientCount = await db.Table<Patient>().CountAsync();
        var appointments = await (from a in db.Table<Appointment>()
                                  join d in db.Table<Doctor>() on a.DoctorId equals d.Id
                                  select new { a.Status, d.ExamPrice }).ToListAsync();
        var income = appointments.Where(a => a.Status == "Đã khám" || a.Status == "Đã đặt").Sum(a => a.ExamPrice);
        return (doctorCount, patientCount, income);
    }
}
