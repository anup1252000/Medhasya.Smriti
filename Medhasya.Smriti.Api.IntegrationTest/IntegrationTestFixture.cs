using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using Medhasya.Smriti.Infrastructure.Persistence;
using Xunit;

namespace Medhasya.Smriti.Api.IntegrationTest;

[CollectionDefinition("Integration Tests")]
public class IntegrationTestCollection : ICollectionFixture<IntegrationTestFixture>
{
}

public class IntegrationTestFixture : IDisposable
{
    public CustomWebApplicationFactory Factory { get; }
    public IServiceScope Scope { get; }
    public ApplicationDbContext Context { get; }
    public SqliteConnection Connection { get; }

    public IntegrationTestFixture()
    {
        Factory = new CustomWebApplicationFactory();
        Connection = new SqliteConnection("DataSource=:memory:");
        Connection.Open();

        var serviceProvider = new ServiceCollection()
            .AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlite(Connection);
                options.EnableDetailedErrors();
                options.EnableSensitiveDataLogging();
            })
            .AddLogging(builder => builder.AddConsole())
            .BuildServiceProvider();

        Scope = serviceProvider.CreateScope();
        Context = Scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Scope.Dispose();
        Connection.Close();
        Connection.Dispose();
        Factory.Dispose();
    }
}