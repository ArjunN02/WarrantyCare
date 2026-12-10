namespace WarrantyCare.WebApi.Models.Products;

public sealed record ApiResponse<T>(int StatusCode, string Message, T? Data);
public sealed record ProductModelResponse(Guid Id, string Name, string Manufacturer, string ModelNumber);
public sealed record WarrantyPolicyResponse(Guid Id, Guid ProductModelId, string Name, int DurationInMonths);
