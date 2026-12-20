using Microsoft.EntityFrameworkCore;

namespace Dorak.Infrastructure.Persistence;

// The EF Core "session" with the database. Empty for now: DbSet<T> properties
// are added here as features introduce entities (Queue, Ticket, ...).
public sealed class DorakDbContext(DbContextOptions<DorakDbContext> options) : DbContext(options)
{
}
