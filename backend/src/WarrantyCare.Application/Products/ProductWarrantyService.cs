using WarrantyCare.Domain.Entities;

namespace WarrantyCare.Application.Products;

public sealed class ProductWarrantyService(IProductWarrantyProcedures procedures)
{
    public async Task<ProcedureResult<IReadOnlyList<ProductModelDto>>> GetProductModelsAsync()
    {
        var result = await procedures.GetProductModelsAsync();
        var data = result.Data?.Select(x => new ProductModelDto(x.Id, x.Name, x.Manufacturer, x.ModelNumber)).ToArray();
        return new ProcedureResult<IReadOnlyList<ProductModelDto>>(result.StatusCode, result.Message, data);
    }

    public async Task<ProcedureResult<IReadOnlyList<WarrantyPolicyDto>>> GetWarrantyPoliciesAsync(Guid productModelId)
    {
        var result = await procedures.GetWarrantyPoliciesAsync(productModelId);
        var data = result.Data?.Select(x => new WarrantyPolicyDto(x.Id, x.ProductModelId, x.Name, x.DurationInMonths)).ToArray();
        return new ProcedureResult<IReadOnlyList<WarrantyPolicyDto>>(result.StatusCode, result.Message, data);
    }

    public async Task<ProcedureResult<RegisteredProductDto>> RegisterProductAsync(Guid customerId, RegisterProductRequest request)
    {
        var result = await procedures.RegisterProductAsync(customerId, request);
        var data = result.Data is null ? null : new RegisteredProductDto(result.Data.Id, result.Data.ProductModelId, result.Data.SerialNumber, result.Data.PurchaseDate);
        return new ProcedureResult<RegisteredProductDto>(result.StatusCode, result.Message, data);
    }
}
