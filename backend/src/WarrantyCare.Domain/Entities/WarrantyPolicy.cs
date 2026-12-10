namespace WarrantyCare.Domain.Entities;

public sealed class WarrantyPolicy
{
    private WarrantyPolicy() { }
    public WarrantyPolicy(Guid productModelId, string name, int durationInMonths)
    {
        if (productModelId == Guid.Empty) throw new ArgumentException("Product model is required.", nameof(productModelId));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Policy name is required.", nameof(name));
        if (durationInMonths <= 0) throw new ArgumentOutOfRangeException(nameof(durationInMonths));
        Id = Guid.NewGuid(); ProductModelId = productModelId; Name = name.Trim(); DurationInMonths = durationInMonths; IsActive = true;
    }
    public static WarrantyPolicy Rehydrate(Guid id, Guid modelId, string name, int months, bool isActive)
        => new() { Id = id, ProductModelId = modelId, Name = name, DurationInMonths = months, IsActive = isActive };
    public Guid Id { get; private set; }
    public Guid ProductModelId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int DurationInMonths { get; private set; }
    public bool IsActive { get; private set; }
}
