using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarrantyCare.Application.Products;
using WarrantyCare.WebApi.Models.Products;

namespace WarrantyCare.WebApi.Controllers;

[ApiController]
[Authorize(Roles = "CUSTOMER")]
[Route("api/customer/products")]
public sealed class CustomerProductsController(ProductWarrantyService products, IValidator<RegisterProductRequest> validator) : ControllerBase
{
    [HttpGet("getMyProducts")]
    public async Task<IActionResult> GetMyProducts()
    {
        var result = await products.GetCustomerProductsAsync(UserId);
        return StatusCode(result.StatusCode, new ApiResponse<IReadOnlyList<CustomerProductDto>>(result.StatusCode, result.Message, result.Data));
    }

    [HttpPost("registerProduct")]
    public async Task<IActionResult> RegisterProduct(RegisterProductRequest request)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(new ApiResponse<object>(400, string.Join(" ", validation.Errors.Select(x => x.ErrorMessage)), null));
        var result = await products.RegisterProductAsync(UserId, request);
        return StatusCode(result.StatusCode, new ApiResponse<RegisteredProductDto>(result.StatusCode, result.Message, result.Data));
    }

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
