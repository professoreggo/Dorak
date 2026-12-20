using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace Dorak.IntegrationTests;

// Test fixture: boots the real API in memory (WebApplicationFactory) against a
// throwaway PostgreSQL container (Testcontainers). Shared by all tests in a class.
public sealed class DorakApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17").Build();

    public Task InitializeAsync() => _postgres.StartAsync();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Point the API at the container instead of the developer's database.
        builder.UseSetting("ConnectionStrings:Dorak", _postgres.GetConnectionString());
    }

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
