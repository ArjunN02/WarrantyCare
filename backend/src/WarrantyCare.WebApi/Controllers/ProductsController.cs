using Microsoft.AspNetCore.Mvc;
using WarrantyCare.Application.Products;
using WarrantyCare.WebApi.Models.Products;

namespace WarrantyCare.WebApi.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(ProductWarrantyService products) : ControllerBase
{
    [HttpGet("getProductModels")]
    public async Task<IActionResult> GetProductModels()
    {
        var result = await products.GetProductModelsAsync();
        return ToResponse(result, data => data?.Select(x =>
            new ProductModelResponse(x.Id, x.Name, x.Manufacturer, x.ModelNumber)).ToArray());
    }

    [HttpGet("getWarrantyPolicies/{productModelId:guid}")]
    public async Task<IActionResult> GetWarrantyPolicies(Guid productModelId)
    {
        var result = await products.GetWarrantyPoliciesAsync(productModelId);
        return ToResponse(result, data => data?.Select(x =>
            new WarrantyPolicyResponse(x.Id, x.ProductModelId, x.Name, x.DurationInMonths)).ToArray());
    }

    private ObjectResult ToResponse<TSource, TResponse>(
        ProcedureResult<TSource> result,
        Func<TSource?, TResponse?> map)
        => StatusCode(result.StatusCode,
            new ApiResponse<TResponse>(result.StatusCode, result.Message, map(result.Data)));
}

