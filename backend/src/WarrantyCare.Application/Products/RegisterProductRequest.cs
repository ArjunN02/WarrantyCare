namespace WarrantyCare.Application.Products;

public sealed class RegisterProductRequest
{
    public Guid ProductModelId { get; init; }
    public Guid WarrantyPolicyId { get; init; }
    public string SerialNumber { get; init; } = string.Empty;
    public DateOnly PurchaseDate { get; init; }
}

