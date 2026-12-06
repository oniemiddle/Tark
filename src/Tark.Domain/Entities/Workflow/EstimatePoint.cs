namespace Tark.Domain.Entities.Workflow;

public sealed class EstimatePoint : Entity
{
    public Guid EstimateId { get; private set; }

    public int Key { get; private set; }

    public string? Description { get; private set; }

    public double Value { get; private set; }

    private EstimatePoint()
    {
    }

    public EstimatePoint(
        Guid estimateId,
        int key,
        double value,
        string? description = null)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            estimateId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfNegative(key);

        EstimateId = estimateId;
        Key = key;
        Value = value;
        Description = description;
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    public void SetValue(double value)
    {
        Value = value;
    }
}
