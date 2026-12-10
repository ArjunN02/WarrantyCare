using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarrantyCare.Application.Repairs;
using WarrantyCare.WebApi.Models.Products;

namespace WarrantyCare.WebApi.Controllers;

[ApiController, Authorize(Roles = "CUSTOMER"), Route("api/customer/repairs")]
public sealed class CustomerRepairsController(RepairService repairs, IValidator<CreateRepairRequest> validator) : ControllerBase
{
    [HttpPost("createRepairRequest")]
    public async Task<IActionResult> CreateRepairRequest(CreateRepairRequest request)
    {
        var errors = await validator.ValidateAsync(request);
        if (!errors.IsValid) return BadRequest(new ApiResponse<object>(400, string.Join(" ", errors.Errors.Select(x => x.ErrorMessage)), null));
        var result = await repairs.CreateRequestAsync(UserId, request);
        return StatusCode(result.StatusCode, new ApiResponse<RepairSummaryDto?>(result.StatusCode, result.Message, result.Data));
    }

    [HttpGet("getMyRepairs")]
    public async Task<IActionResult> GetMyRepairs()
    {
        var result = await repairs.GetCustomerRepairsAsync(UserId);
        return StatusCode(result.StatusCode, new ApiResponse<IReadOnlyList<RepairSummaryDto>>(result.StatusCode, result.Message, result.Data));
    }

    [HttpPost("respondToEstimate/{repairId:guid}")]
    public async Task<IActionResult> RespondToEstimate(Guid repairId, [FromQuery] bool accept)
    {
        var result = await repairs.RespondToEstimateAsync(repairId, UserId, accept);
        return StatusCode(result.StatusCode, new ApiResponse<RepairEstimateDto?>(result.StatusCode, result.Message, result.Data));
    }

    [HttpGet("getRepairHistory/{repairId:guid}")]
    public async Task<IActionResult> GetRepairHistory(Guid repairId)
    {
        var result = await repairs.GetHistoryAsync(repairId, UserId, Role);
        return StatusCode(result.StatusCode, new ApiResponse<IReadOnlyList<RepairHistoryDto>>(result.StatusCode, result.Message, result.Data));
    }

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string Role => User.FindFirstValue(ClaimTypes.Role)!;
}
