using Dorak.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Dorak.IntegrationTests;

// Proves the database (not C# code) rejects a duplicate ticket number in a queue.
public sealed class TicketUniquenessTests(DorakApiFactory factory) : IClassFixture<DorakApiFactory>
{
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;

    [Fact]
    public async Task Same_number_in_same_queue_is_rejected_by_unique_index()
    {
        // Arrange: a real business and queue, otherwise the foreign key would fail
        // first and the test would pass for the wrong reason.
        var queue = await CreateQueueAsync();

        // Act: two separate DbContexts, like two separate requests. The first
        // ticket is committed; the second one reuses its number.
        await using (var first = factory.CreateDbContext())
        {
            first.Tickets.Add(new Ticket(queue.Id, number: 1, Now));
            await first.SaveChangesAsync();
        }

        await using var second = factory.CreateDbContext();
        second.Tickets.Add(new Ticket(queue.Id, number: 1, Now));
        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => second.SaveChangesAsync());

        // Assert: EF wraps the driver's error. Check it is exactly a unique
        // violation (SQLSTATE 23505) on our index, not some other failure.
        var pg = Assert.IsType<PostgresException>(ex.InnerException);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, pg.SqlState);
        Assert.Equal("IX_Tickets_QueueId_Number", pg.ConstraintName);
    }

    [Fact]
    public async Task Same_number_in_different_queues_is_allowed()
    {
        // Every queue counts from 1, so the index must be on (QueueId, Number),
        // not on Number alone.
        var queueA = await CreateQueueAsync();
        var queueB = await CreateQueueAsync();

        await using (var db = factory.CreateDbContext())
        {
            db.Tickets.Add(new Ticket(queueA.Id, number: 1, Now));
            db.Tickets.Add(new Ticket(queueB.Id, number: 1, Now, customerContact: "+20 100 000 0000"));
            await db.SaveChangesAsync();
        }

        // Read back from a fresh context so we see what is really stored.
        await using var check = factory.CreateDbContext();
        var tickets = await check.Tickets
            .Where(t => t.QueueId == queueA.Id || t.QueueId == queueB.Id)
            .ToListAsync();

        Assert.Equal(2, tickets.Count);
        Assert.All(tickets, t => Assert.Equal(TicketStatus.Waiting, t.Status));
    }

    // Each test makes its own business and queue (new Guids), so tests sharing the
    // same database never see each other's rows.
    private async Task<Queue> CreateQueueAsync()
    {
        await using var db = factory.CreateDbContext();
        var business = new Business("Test barber", Now);
        var queue = new Queue(business.Id, "Haircuts", Now);
        db.Businesses.Add(business);
        db.Queues.Add(queue);
        await db.SaveChangesAsync();
        return queue;
    }
}
