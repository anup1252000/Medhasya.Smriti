using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using Xunit;

namespace Medhasya.Smriti.Api.IntegrationTest;

[Collection("Integration Tests")]
public abstract class TestBase
{
    protected readonly CustomWebApplicationFactory Factory;
    protected readonly HttpClient Client;
    protected readonly Infrastructure.Persistence.ApplicationDbContext Context;

    protected TestBase(IntegrationTestFixture fixture)
    {
        Factory = fixture.Factory;
        Client = Factory.CreateClient();
        Context = fixture.Context;

        Client.DefaultRequestHeaders.Accept.Clear();
        Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    protected async Task ResetDatabaseAsync()
    {
        await Context.Database.EnsureDeletedAsync();
        await Context.Database.EnsureCreatedAsync();
    }
}