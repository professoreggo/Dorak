namespace Dorak.Domain.Entities;

public sealed class Business
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public Business(string name, DateTimeOffset createdAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        // Guid v7 = timestamp + random. Unguessable (safe in a public URL) but
        // roughly ordered by creation time, so B-tree index inserts stay at the
        // "end" of the index instead of scattering like random Guid v4 keys.
        Id = Guid.CreateVersion7();
        Name = name;
        CreatedAt = createdAt;
    }
}
