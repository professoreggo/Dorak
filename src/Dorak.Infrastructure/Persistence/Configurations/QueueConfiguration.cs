using Dorak.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dorak.Infrastructure.Persistence.Configurations;

public sealed class QueueConfiguration : IEntityTypeConfiguration<Queue>
{
    public void Configure(EntityTypeBuilder<Queue> builder)
    {
        builder.HasKey(q => q.Id);
        builder.Property(q => q.Id).ValueGeneratedNever();

        builder.Property(q => q.Name).HasMaxLength(200);

        // Foreign key without navigation properties: the entities only carry the
        // id. Restrict (instead of the default Cascade) means deleting a business
        // that still has queues fails, rather than silently wiping its data.
        builder.HasOne<Business>()
            .WithMany()
            .HasForeignKey(q => q.BusinessId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
