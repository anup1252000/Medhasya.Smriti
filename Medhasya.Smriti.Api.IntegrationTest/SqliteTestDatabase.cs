using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Api.IntegrationTest;

public class SqliteTestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public SqliteTestDatabase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        // Create the schema in the database
        using var context = new ApplicationDbContext(options);
        context.Database.EnsureCreated();
    }

    public DbContextOptions<ApplicationDbContext> CreateOptions()
    {
        return new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;
    }

    public void Dispose()
    {
        _connection.Close();
    }
}