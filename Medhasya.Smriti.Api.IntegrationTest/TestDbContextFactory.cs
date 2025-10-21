using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Data.Sqlite;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Api.IntegrationTest;

public class TestDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    private readonly SqliteConnection _connection;

    public TestDbContextFactory()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
    }

    public ApplicationDbContext CreateDbContext(string[] args = null!)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors()
            .Options;

        return new ApplicationDbContext(options);
    }

    public void Dispose()
    {
        _connection.Close();
        _connection.Dispose();
    }
}