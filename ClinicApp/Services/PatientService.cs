using ClinicApp.Models;

namespace ClinicApp.Services;

public class PatientService
{
    private readonly DatabaseService _databaseService;

    public PatientService(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task<List<Patient>> GetPatientsAsync(string? keyword = null, string? phone = null, string? address = null)
    {
        var db = await _databaseService.GetConnectionAsync();
        var query = db.Table<Patient>().AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(p => p.FullName.Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(phone))
        {
            query = query.Where(p => p.Phone.Contains(phone));
        }

        if (!string.IsNullOrWhiteSpace(address))
        {
            query = query.Where(p => p.Address.Contains(address));
        }

        return await query.ToListAsync();
    }

    public async Task<Patient?> GetAsync(int id)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.FindAsync<Patient>(id);
    }

    public async Task<int> SaveAsync(Patient patient)
    {
        var db = await _databaseService.GetConnectionAsync();
        if (patient.Id == 0)
        {
            return await db.InsertAsync(patient);
        }

        return await db.UpdateAsync(patient);
    }

    public async Task<int> DeleteAsync(Patient patient)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.DeleteAsync(patient);
    }
}
