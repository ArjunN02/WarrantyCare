namespace WarrantyCare.Application.Products;

public sealed record ProductModelDto(Guid Id, string Name, string Manufacturer, string ModelNumber);
public sealed record WarrantyPolicyDto(Guid Id, Guid ProductModelId, string Name, int DurationInMonths);
public sealed record RegisteredProductDto(Guid Id, Guid ProductModelId, string SerialNumber, DateOnly PurchaseDate);
