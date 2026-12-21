using Dorak.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Dorak.Infrastructure.Persistence;

// The EF Core "session" with the database. It is also a Unit of Work: changes to
// tracked entities are collected and written in one transaction by SaveChanges().
public sealed class DorakDbContext(DbContextOptions<DorakDbContext> options) : DbContext(options)
{
    public DbSet<Business> Businesses => Set<Business>();
    public DbSet<Queue> Queues => Set<Queue>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration<T> in this assembly
        // (Persistence/Configurations), so this method doesn't grow per entity.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DorakDbContext).Assembly);
    }
}
