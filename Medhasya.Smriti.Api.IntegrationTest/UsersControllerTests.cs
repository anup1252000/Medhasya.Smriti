using System.Net;
using System.Net.Http.Json;
using Xunit;
using Medhasya.Smriti.Application.Users.Commands;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Api.IntegrationTest;

[Collection("Integration Tests")]
public class UsersControllerTests : IntegrationTestBase
{
    public UsersControllerTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
    }

    [Fact]
    public async Task Create_User_Returns_Created_And_Can_Be_Retrieved()
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = "test@example.com",
            FirstName = "John",
            LastName = "Doe",
            Headline = "Software Developer",
            About = "Test about",
            Location = "Test Location",
            ProfileImageUrl = "https://example.com/image.jpg"
        };

        // Act - Create
        var createResponse = await Client.PostAsJsonAsync("/api/users", command);

        // Assert - Create
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var userId = await createResponse.Content.ReadFromJsonAsync<Guid>();
        Assert.NotEqual(Guid.Empty, userId);

        // Act - Get
        var getResponse = await Client.GetAsync($"/api/users/{userId}");

        // Assert - Get
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var user = await getResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(user);
        Assert.Equal(command.Email, user.Email);
        Assert.Equal(command.FirstName, user.FirstName);
        Assert.Equal(command.LastName, user.LastName);
        Assert.Equal(command.Headline, user.Headline);
        Assert.Equal(command.About, user.About);
        Assert.Equal(command.Location, user.Location);
        Assert.Equal(command.ProfileImageUrl, user.ProfileImageUrl);
    }
}