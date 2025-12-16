using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Api.IntegrationTest;

public class TestDatabaseProvider : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<ApplicationDbContext> _contextOptions;

    public TestDatabaseProvider()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _contextOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .EnableSensitiveDataLogging()
            .Options;

        // Create the schema in the database
        using var context = new ApplicationDbContext(_contextOptions);
        context.Database.EnsureCreated();
    }

    public ApplicationDbContext CreateContext()
        => new ApplicationDbContext(_contextOptions);

    public void Dispose() => _connection.Dispose();
}