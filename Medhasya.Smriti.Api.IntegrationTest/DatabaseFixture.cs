using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Medhasya.Smriti.Infrastructure.Persistence;
using Xunit;

namespace Medhasya.Smriti.Api.IntegrationTest;

public class DatabaseFixture : IAsyncLifetime, IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<ApplicationDbContext> _options;

    public DatabaseFixture()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = CreateDbContext();
        context.Database.EnsureCreated();
    }

    public ApplicationDbContext CreateDbContext()
    {
        return new ApplicationDbContext(_options);
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose()
    {
        _connection.Close();
        _connection.Dispose();
    }
}