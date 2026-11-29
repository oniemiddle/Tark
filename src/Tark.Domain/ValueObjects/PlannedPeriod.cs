namespace Tark.Domain.ValueObjects;

public sealed record PlannedPeriod
{
    public DateTimeOffset? Start { get; private set; }

    public DateTimeOffset? End { get; private set; }

    public PlannedPeriod(DateTimeOffset? start, DateTimeOffset? end)
    {
        if (start.HasValue && end.HasValue && start > end)
        {
            throw new ArgumentException(
                "Planned start cannot be later than planned end.");
        }

        Start = start;
        End = end;
    }
}
