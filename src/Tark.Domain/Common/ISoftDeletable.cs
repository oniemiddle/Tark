namespace Tark.Domain.Common;

public interface ISoftDeletable
{
    DateTimeOffset? DeletedAt { get; }
}
