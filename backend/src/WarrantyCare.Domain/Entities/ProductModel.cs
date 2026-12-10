namespace WarrantyCare.Domain.Entities;

public sealed class ProductModel
{
    private ProductModel() { }
    public ProductModel(string name, string manufacturer, string modelNumber)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Product name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(manufacturer)) throw new ArgumentException("Manufacturer is required.", nameof(manufacturer));
        if (string.IsNullOrWhiteSpace(modelNumber)) throw new ArgumentException("Model number is required.", nameof(modelNumber));
        Id = Guid.NewGuid(); Name = name.Trim(); Manufacturer = manufacturer.Trim(); ModelNumber = modelNumber.Trim(); IsActive = true;
    }
    public static ProductModel Rehydrate(Guid id, string name, string manufacturer, string modelNumber, bool isActive)
        => new() { Id = id, Name = name, Manufacturer = manufacturer, ModelNumber = modelNumber, IsActive = isActive };
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Manufacturer { get; private set; } = string.Empty;
    public string ModelNumber { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
}
