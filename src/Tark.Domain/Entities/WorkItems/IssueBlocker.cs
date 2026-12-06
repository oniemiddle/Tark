namespace Tark.Domain.Entities.WorkItems;

/// <summary>
/// Canonical blocking edge: BlockId is blocked by BlockedById.
/// </summary>
public sealed class IssueBlocker : Entity
{
    public Guid BlockId { get; private set; }

    public Guid BlockedById { get; private set; }

    private IssueBlocker()
    {
    }

    public IssueBlocker(Guid blockId, Guid blockedById)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(blockId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfEqual(blockedById, Guid.Empty);

        if (blockId == blockedById)
            throw new InvalidOperationException(
                "An issue cannot block itself.");

        BlockId = blockId;
        BlockedById = blockedById;
    }
}
