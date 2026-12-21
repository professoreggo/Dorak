namespace Dorak.Domain.Entities;

public sealed class Ticket
{
    public Guid Id { get; private set; }
    public Guid QueueId { get; private set; }
    public int Number { get; private set; }
    public TicketStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public string? CustomerContact { get; private set; }

    public Ticket(Guid queueId, int number, DateTimeOffset createdAt, string? customerContact = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(number);

        Id = Guid.CreateVersion7();
        QueueId = queueId;
        Number = number;
        Status = TicketStatus.Waiting; // every ticket starts in the waiting line
        CreatedAt = createdAt;
        CustomerContact = customerContact;
    }
}
