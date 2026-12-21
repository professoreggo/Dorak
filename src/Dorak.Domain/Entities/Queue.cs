namespace Dorak.Domain.Entities;

public sealed class Queue
{
    public Guid Id { get; private set; }
    public Guid BusinessId { get; private set; }
    public string Name { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public Queue(Guid businessId, string name, DateTimeOffset createdAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Id = Guid.CreateVersion7();
        BusinessId = businessId;
        Name = name;
        CreatedAt = createdAt;
    }
}
