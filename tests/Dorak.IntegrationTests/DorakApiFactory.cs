using Dorak.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace Dorak.IntegrationTests;

// Test fixture: boots the real API in memory (WebApplicationFactory) against a
// throwaway PostgreSQL container (Testcontainers). Shared by all tests in a class.
public sealed class DorakApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17").Build();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        // Build the schema with the real migrations (not EnsureCreated), so the
        // tests also prove that the migrations themselves work.
        await using var db = CreateDbContext();
        await db.Database.MigrateAsync();
    }

    // A fresh DbContext from its own DI scope, like one HTTP request would get.
    // The caller disposes it; the scope is released along with the context.
    public DorakDbContext CreateDbContext() 
    {
        return Services.CreateScope().ServiceProvider.GetRequiredService<DorakDbContext>();
    }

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
