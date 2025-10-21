using Xunit;

namespace Medhasya.Smriti.Api.IntegrationTest;

[CollectionDefinition("Integration Tests")]
public class TestCollection : ICollectionFixture<SqliteWebApplicationFactory>
{
    // This class is empty but required to define the test collection
}