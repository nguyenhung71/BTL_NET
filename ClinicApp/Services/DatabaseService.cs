using ClinicApp.Models;
using SQLite;

namespace ClinicApp.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _connection;
    private const string DatabaseName = "clinic.db3";

    public async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection != null)
        {
            return _connection;
        }

        var databasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseName);
        _connection = new SQLiteAsyncConnection(databasePath);
        await _connection.CreateTableAsync<UserAccount>();
        await _connection.CreateTableAsync<Patient>();
        await _connection.CreateTableAsync<Doctor>();
        await _connection.CreateTableAsync<Department>();
        await _connection.CreateTableAsync<Appointment>();
        return _connection;
    }
}
