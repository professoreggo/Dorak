using System.Net;

namespace Dorak.IntegrationTests;

public sealed class HealthEndpointTests(DorakApiFactory factory) : IClassFixture<DorakApiFactory>
{
    [Fact]
    public async Task Health_returns_200_when_database_is_reachable()
    {
        // Arrange / Act / Assert shape

        var client = factory.CreateClient();                   // Arrange: an HttpClient wired to the in-memory API 
        var response = await client.GetAsync("/health");       // Act: send a real HTTP request
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);  // Assert: 200 and healthy
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}
