using Dorak.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dorak.Infrastructure.Persistence.Configurations;

public sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();

        // Store the enum as text ("Waiting", "Called"...) instead of 0, 1...
        // Readable in SQL, and reordering the enum can't corrupt existing rows.
        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        // Nullable in C# (string?) => nullable column. Contact is optional.
        builder.Property(t => t.CustomerContact).HasMaxLength(200);

        builder.HasOne<Queue>()
            .WithMany()
            .HasForeignKey(t => t.QueueId)
            .OnDelete(DeleteBehavior.Restrict);

        // THE rule: within one queue a number can exist only once. PostgreSQL
        // enforces this for every writer (two racing requests, a bug, manual SQL),
        // which application code alone can't. The index also serves
        // "WHERE QueueId = ..." lookups, because QueueId is its first column.
        builder.HasIndex(t => new { t.QueueId, t.Number }).IsUnique();
    }
}
