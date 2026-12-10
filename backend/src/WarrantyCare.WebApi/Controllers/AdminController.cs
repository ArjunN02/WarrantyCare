using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarrantyCare.Application.Repairs;
using WarrantyCare.Application.Accounts;
using FluentValidation;
using WarrantyCare.WebApi.Models.Products;

namespace WarrantyCare.WebApi.Controllers;

[ApiController, Authorize(Roles = "MANUFACTURER_ADMIN"), Route("api/admin")]
public sealed class AdminController(RepairService repairs, AccountService accounts, IValidator<RegisterTechnicianRequest> technicianValidator,
    IValidator<CreateServiceCentreRequest> serviceCentreValidator) : ControllerBase
{
    [HttpGet("getDashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var result = await repairs.GetAdminDashboardAsync();
        return StatusCode(result.StatusCode, new ApiResponse<AdminDashboardDto?>(result.StatusCode, result.Message, result.Data));
    }

    [HttpPost("assignRepair/{repairId:guid}")]
    public async Task<IActionResult> AssignRepair(Guid repairId, [FromQuery] Guid technicianId)
    {
        var result = await repairs.AssignRepairAsync(repairId, Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), technicianId);
        return StatusCode(result.StatusCode, new ApiResponse<RepairSummaryDto?>(result.StatusCode, result.Message, result.Data));
    }

    [HttpGet("getTechnicians")]
    public async Task<IActionResult> GetTechnicians()
    {
        var result = await accounts.GetTechniciansAsync(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
        return StatusCode(result.StatusCode, new ApiResponse<IReadOnlyList<TechnicianDto>>(result.StatusCode, result.Message, result.Data));
    }

    [HttpPost("registerTechnician")]
    public async Task<IActionResult> RegisterTechnician(RegisterTechnicianRequest request)
    {
        var validation = await technicianValidator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(new ApiResponse<object>(400, string.Join(" ", validation.Errors.Select(x => x.ErrorMessage)), null));
        var result = await accounts.RegisterTechnicianAsync(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), request);
        return StatusCode(result.StatusCode, new ApiResponse<AccountDto>(result.StatusCode, result.Message, result.Data));
    }

    [HttpGet("getServiceCentres")]
    public async Task<IActionResult> GetServiceCentres()
    {
        var result = await accounts.GetServiceCentresAsync(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
        return StatusCode(result.StatusCode, new ApiResponse<IReadOnlyList<ServiceCentreDto>>(result.StatusCode, result.Message, result.Data));
    }

    [HttpPost("createServiceCentre")]
    public async Task<IActionResult> CreateServiceCentre(CreateServiceCentreRequest request)
    {
        var validation = await serviceCentreValidator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(new ApiResponse<object>(400, string.Join(" ", validation.Errors.Select(x => x.ErrorMessage)), null));
        var result = await accounts.CreateServiceCentreAsync(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), request);
        return StatusCode(result.StatusCode, new ApiResponse<ServiceCentreDto?>(result.StatusCode, result.Message, result.Data));
    }
}
