namespace WarrantyCare.Application.Products;

public sealed record ProductModelDto(Guid Id, string Name, string Manufacturer, string ModelNumber);
public sealed record WarrantyPolicyDto(Guid Id, Guid ProductModelId, string Name, int DurationInMonths);
public sealed record RegisteredProductDto(Guid Id, Guid ProductModelId, string SerialNumber, DateOnly PurchaseDate);
public sealed record CustomerProductDto(Guid Id, Guid ProductModelId, string ProductName, string Manufacturer, string ModelNumber,
    string SerialNumber, DateOnly PurchaseDate, DateOnly WarrantyEndDate, bool IsUnderWarranty);
public sealed record CreateProductModelRequest(string Name, string Manufacturer, string ModelNumber);
public sealed record CreateWarrantyPolicyRequest(Guid ProductModelId, string Name, int DurationInMonths);
