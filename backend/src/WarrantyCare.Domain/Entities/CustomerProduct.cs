namespace WarrantyCare.Domain.Entities;

public sealed record CustomerProduct(Guid Id, Guid ProductModelId, string ProductName, string Manufacturer,
    string ModelNumber, string SerialNumber, DateOnly PurchaseDate, DateOnly WarrantyEndDate, bool IsUnderWarranty);
