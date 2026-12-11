using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarrantyCare.Application.Products;
using WarrantyCare.WebApi.Models.Products;

namespace WarrantyCare.WebApi.Controllers;

[ApiController, Authorize(Roles = "MANUFACTURER_ADMIN"), Route("api/admin/catalog")]
public sealed class AdminCatalogController(ProductWarrantyService products,
    IValidator<CreateProductModelRequest> modelValidator, IValidator<CreateWarrantyPolicyRequest> policyValidator) : ControllerBase
{
    [HttpPost("createProductModel")]
    public async Task<IActionResult> CreateProductModel(CreateProductModelRequest request)
    {
        var validation = await modelValidator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(new ApiResponse<object>(400, string.Join(" ", validation.Errors.Select(x => x.ErrorMessage)), null));
        var result = await products.CreateProductModelAsync(UserId, request);
        return StatusCode(result.StatusCode, new ApiResponse<ProductModelDto?>(result.StatusCode, result.Message, result.Data));
    }

    [HttpPost("createWarrantyPolicy")]
    public async Task<IActionResult> CreateWarrantyPolicy(CreateWarrantyPolicyRequest request)
    {
        var validation = await policyValidator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(new ApiResponse<object>(400, string.Join(" ", validation.Errors.Select(x => x.ErrorMessage)), null));
        var result = await products.CreateWarrantyPolicyAsync(UserId, request);
        return StatusCode(result.StatusCode, new ApiResponse<WarrantyPolicyDto?>(result.StatusCode, result.Message, result.Data));
    }

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
