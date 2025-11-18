using ClinicApp.Models;

namespace ClinicApp.Services;

public class DoctorService
{
    private readonly DatabaseService _databaseService;

    public DoctorService(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task<List<Doctor>> GetDoctorsAsync(string? keyword = null, string? phone = null, string? address = null, string? status = null, string? academicRank = null)
    {
        var db = await _databaseService.GetConnectionAsync();
        var query = db.Table<Doctor>().AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(d => d.FullName.Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(phone))
        {
            query = query.Where(d => d.Phone.Contains(phone));
        }

        if (!string.IsNullOrWhiteSpace(address))
        {
            query = query.Where(d => d.Address.Contains(address));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(d => d.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(academicRank))
        {
            query = query.Where(d => d.AcademicRank == academicRank);
        }

        return await query.ToListAsync();
    }

    public async Task<Doctor?> GetAsync(int id)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.FindAsync<Doctor>(id);
    }

    public async Task<int> SaveAsync(Doctor doctor)
    {
        var db = await _databaseService.GetConnectionAsync();
        if (doctor.Id == 0)
        {
            return await db.InsertAsync(doctor);
        }

        return await db.UpdateAsync(doctor);
    }

    public async Task<int> DeleteAsync(Doctor doctor)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.DeleteAsync(doctor);
    }
}
