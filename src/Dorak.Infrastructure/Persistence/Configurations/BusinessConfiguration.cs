using Dorak.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dorak.Infrastructure.Persistence.Configurations;

// Fluent API mapping: keeps database details (lengths, keys, indexes) out of Domain.
public sealed class BusinessConfiguration : IEntityTypeConfiguration<Business>
{
    public void Configure(EntityTypeBuilder<Business> builder)
    {
        builder.HasKey(b => b.Id);
        // The Domain creates the Guid itself, so EF must not try to generate one.
        builder.Property(b => b.Id).ValueGeneratedNever();

        builder.Property(b => b.Name).HasMaxLength(200);
    }
}
