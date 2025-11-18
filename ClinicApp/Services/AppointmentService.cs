using ClinicApp.Models;

namespace ClinicApp.Services;

public class AppointmentService
{
    private readonly DatabaseService _databaseService;

    public AppointmentService(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task<List<Appointment>> GetAppointmentsAsync(string? keyword = null, string? phone = null, string? address = null, DateTime? date = null)
    {
        var db = await _databaseService.GetConnectionAsync();
        var query = from a in db.Table<Appointment>()
                    join p in db.Table<Patient>() on a.PatientId equals p.Id
                    join d in db.Table<Doctor>() on a.DoctorId equals d.Id
                    select new Appointment
                    {
                        Id = a.Id,
                        PatientId = a.PatientId,
                        DoctorId = a.DoctorId,
                        Date = a.Date,
                        Location = a.Location,
                        Status = a.Status,
                        PatientName = p.FullName,
                        PatientPhone = p.Phone,
                        DoctorName = d.FullName,
                        DoctorPhone = d.Phone,
                        CreatedAt = a.CreatedAt
                    };

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(a => a.PatientName!.Contains(keyword) || a.DoctorName!.Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(phone))
        {
            query = query.Where(a => (a.PatientPhone != null && a.PatientPhone.Contains(phone)) || (a.DoctorPhone != null && a.DoctorPhone.Contains(phone)));
        }

        if (!string.IsNullOrWhiteSpace(address))
        {
            query = query.Where(a => a.Location.Contains(address));
        }

        if (date.HasValue)
        {
            var target = date.Value.Date;
            query = query.Where(a => a.Date.Date == target);
        }

        return await query.ToListAsync();
    }

    public async Task<int> SaveAsync(Appointment appointment)
    {
        var db = await _databaseService.GetConnectionAsync();
        if (appointment.Id == 0)
        {
            return await db.InsertAsync(appointment);
        }

        return await db.UpdateAsync(appointment);
    }

    public async Task<int> DeleteAsync(Appointment appointment)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.DeleteAsync(appointment);
    }
}
