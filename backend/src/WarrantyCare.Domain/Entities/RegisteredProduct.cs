namespace WarrantyCare.Domain.Entities;

public sealed class RegisteredProduct
{
    private RegisteredProduct() { }
    public RegisteredProduct(Guid customerId, Guid modelId, Guid policyId, string serialNumber, DateOnly purchaseDate)
    {
        if (customerId == Guid.Empty || modelId == Guid.Empty || policyId == Guid.Empty) throw new ArgumentException("Customer, product model, and warranty policy are required.");
        if (string.IsNullOrWhiteSpace(serialNumber)) throw new ArgumentException("Serial number is required.", nameof(serialNumber));
        if (purchaseDate > DateOnly.FromDateTime(DateTime.UtcNow)) throw new ArgumentException("Purchase date cannot be in the future.", nameof(purchaseDate));
        Id = Guid.NewGuid(); CustomerId = customerId; ProductModelId = modelId; WarrantyPolicyId = policyId; SerialNumber = serialNumber.Trim(); PurchaseDate = purchaseDate;
    }
    public static RegisteredProduct Rehydrate(Guid id, Guid customerId, Guid modelId, Guid policyId, string serial, DateOnly purchased)
        => new() { Id = id, CustomerId = customerId, ProductModelId = modelId, WarrantyPolicyId = policyId, SerialNumber = serial, PurchaseDate = purchased };
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid ProductModelId { get; private set; }
    public Guid WarrantyPolicyId { get; private set; }
    public string SerialNumber { get; private set; } = string.Empty;
    public DateOnly PurchaseDate { get; private set; }
}
