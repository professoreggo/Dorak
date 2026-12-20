using System.Net;

namespace Dorak.IntegrationTests;

public sealed class HealthEndpointTests(DorakApiFactory factory) : IClassFixture<DorakApiFactory>
{
    [Fact]
    public async Task Health_returns_200_when_database_is_reachable()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}
