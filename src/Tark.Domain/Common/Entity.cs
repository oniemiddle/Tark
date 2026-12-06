namespace Tark.Domain.Common;

/// <summary>
/// Base type for every persisted entity. Timestamps are maintained by the
/// persistence layer; DeletedAt implements soft delete.
/// </summary>
public abstract class Entity : IEntity, ISoftDeletable
{
    protected Entity()
    {
    }

    protected Entity(Guid id)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(id, Guid.Empty);
        Id = id;
    }

    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? UpdatedAt { get; private set; }

    public DateTimeOffset? DeletedAt { get; private set; }
}
