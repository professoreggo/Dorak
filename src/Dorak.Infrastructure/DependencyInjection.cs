using Dorak.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dorak.Infrastructure;

public static class DependencyInjection
{
    // Each layer registers its own services; Program.cs (the composition root)
    // just calls AddInfrastructure() without knowing the details.
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Dorak")
            ?? throw new InvalidOperationException(
                "Connection string 'Dorak' is missing. Set it with user-secrets locally " +
                "or the ConnectionStrings__Dorak environment variable in other environments.");

        services.AddDbContext<DorakDbContext>(options => options.UseNpgsql(connectionString));

        return services;
    }
}
