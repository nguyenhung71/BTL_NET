using ClinicApp.Models;

namespace ClinicApp.Services;

public class DepartmentService
{
    private readonly DatabaseService _databaseService;

    public DepartmentService(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task<List<Department>> GetDepartmentsAsync(string? keyword = null, string? address = null)
    {
        var db = await _databaseService.GetConnectionAsync();
        var query = db.Table<Department>().AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(d => d.Name.Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(address))
        {
            query = query.Where(d => d.Address.Contains(address));
        }

        return await query.ToListAsync();
    }

    public async Task<int> SaveAsync(Department department)
    {
        var db = await _databaseService.GetConnectionAsync();
        if (department.Id == 0)
        {
            return await db.InsertAsync(department);
        }

        return await db.UpdateAsync(department);
    }

    public async Task<int> DeleteAsync(Department department)
    {
        var db = await _databaseService.GetConnectionAsync();
        return await db.DeleteAsync(department);
    }
}
