using Dorak.Infrastructure;
using Dorak.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);

// Health check: asks EF Core "can you connect?" so /health reflects the real
// API -> EF -> Npgsql -> PostgreSQL path, not just "the process is alive".
builder.Services.AddHealthChecks()
    .AddDbContextCheck<DorakDbContext>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 200 "Healthy" when the database is reachable, 503 "Unhealthy" when not.
app.MapHealthChecks("/health");

app.Run();
