using Mapster;
using WarrantyCare.Domain.Entities;

namespace WarrantyCare.Application.Products;

public sealed class ProductWarrantyService(IProductWarrantyProcedures procedures)
{
    public async Task<ProcedureResult<IReadOnlyList<ProductModelDto>>> GetProductModelsAsync()
    {
        var result = await procedures.GetProductModelsAsync();
        var data = result.Data?.Adapt<ProductModelDto[]>();
        return new ProcedureResult<IReadOnlyList<ProductModelDto>>(result.StatusCode, result.Message, data);
    }

    public async Task<ProcedureResult<IReadOnlyList<WarrantyPolicyDto>>> GetWarrantyPoliciesAsync(Guid productModelId)
    {
        var result = await procedures.GetWarrantyPoliciesAsync(productModelId);
        var data = result.Data?.Adapt<WarrantyPolicyDto[]>();
        return new ProcedureResult<IReadOnlyList<WarrantyPolicyDto>>(result.StatusCode, result.Message, data);
    }

    public async Task<ProcedureResult<RegisteredProductDto>> RegisterProductAsync(Guid customerId, RegisterProductRequest request)
    {
        var result = await procedures.RegisterProductAsync(customerId, request);
        var data = result.Data?.Adapt<RegisteredProductDto>();
        return new ProcedureResult<RegisteredProductDto>(result.StatusCode, result.Message, data);
    }

    public async Task<ProcedureResult<IReadOnlyList<CustomerProductDto>>> GetCustomerProductsAsync(Guid customerId)
    {
        var result = await procedures.GetCustomerProductsAsync(customerId);
        var data = result.Data?.Adapt<CustomerProductDto[]>();
        return new ProcedureResult<IReadOnlyList<CustomerProductDto>>(result.StatusCode, result.Message, data);
    }

    public async Task<ProcedureResult<ProductModelDto?>> CreateProductModelAsync(Guid adminId, CreateProductModelRequest request)
    {
        var result = await procedures.CreateProductModelAsync(adminId, request);
        var dto = result.Data?.Adapt<ProductModelDto>();
        return new(result.StatusCode, result.Message, dto);
    }

    public async Task<ProcedureResult<WarrantyPolicyDto?>> CreateWarrantyPolicyAsync(Guid adminId, CreateWarrantyPolicyRequest request)
    {
        var result = await procedures.CreateWarrantyPolicyAsync(adminId, request);
        var dto = result.Data?.Adapt<WarrantyPolicyDto>();
        return new(result.StatusCode, result.Message, dto);
    }
}
