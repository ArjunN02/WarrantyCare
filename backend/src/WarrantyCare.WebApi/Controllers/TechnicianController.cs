using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarrantyCare.Application.Repairs;
using WarrantyCare.WebApi.Models.Products;
using WarrantyCare.Application.RepairSuggestions;

namespace WarrantyCare.WebApi.Controllers;

[ApiController, Authorize(Roles = "TECHNICIAN"), Route("api/technician")]
public sealed class TechnicianController(RepairService repairs, IValidator<SaveDiagnosisRequest> diagnosisValidator,
    IValidator<SubmitEstimateRequest> estimateValidator, IValidator<CompleteRepairRequest> completionValidator,
    IValidator<RecordPartUsedRequest> partValidator, RepairSuggestionService repairSuggestions) : ControllerBase
{
    [HttpGet("getJobQueue")]
    public async Task<IActionResult> GetJobQueue()
    {
        var result = await repairs.GetTechnicianQueueAsync(UserId);
        return StatusCode(result.StatusCode, new ApiResponse<IReadOnlyList<RepairSummaryDto>>(result.StatusCode, result.Message, result.Data));
    }

    [HttpPost("saveDiagnosis/{repairId:guid}")]
    public async Task<IActionResult> SaveDiagnosis(Guid repairId, SaveDiagnosisRequest request)
    {
        var errors = await diagnosisValidator.ValidateAsync(request);
        if (!errors.IsValid) return BadRequest(new ApiResponse<object>(400, string.Join(" ", errors.Errors.Select(x => x.ErrorMessage)), null));
        var result = await repairs.SaveDiagnosisAsync(repairId, UserId, request);
        return StatusCode(result.StatusCode, new ApiResponse<RepairDiagnosisDto?>(result.StatusCode, result.Message, result.Data));
    }

    [HttpPost("submitEstimate/{repairId:guid}")]
    public async Task<IActionResult> SubmitEstimate(Guid repairId, SubmitEstimateRequest request)
    {
        var errors = await estimateValidator.ValidateAsync(request);
        if (!errors.IsValid) return BadRequest(new ApiResponse<object>(400, string.Join(" ", errors.Errors.Select(x => x.ErrorMessage)), null));
        var result = await repairs.SubmitEstimateAsync(repairId, UserId, request);
        return StatusCode(result.StatusCode, new ApiResponse<RepairEstimateDto?>(result.StatusCode, result.Message, result.Data));
    }

    [HttpPost("startRepair/{repairId:guid}")]
    public async Task<IActionResult> StartRepair(Guid repairId)
    {
        var result = await repairs.StartRepairAsync(repairId, UserId);
        return StatusCode(result.StatusCode, new ApiResponse<RepairSummaryDto?>(result.StatusCode, result.Message, result.Data));
    }

    [HttpPost("completeRepair/{repairId:guid}")]
    public async Task<IActionResult> CompleteRepair(Guid repairId, CompleteRepairRequest request)
    {
        var errors = await completionValidator.ValidateAsync(request);
        if (!errors.IsValid) return BadRequest(new ApiResponse<object>(400, string.Join(" ", errors.Errors.Select(x => x.ErrorMessage)), null));
        var result = await repairs.CompleteRepairAsync(repairId, UserId, request);
        return StatusCode(result.StatusCode, new ApiResponse<ServiceReportDto?>(result.StatusCode, result.Message, result.Data));
    }

    [HttpPost("recordPartUsed/{repairId:guid}")]
    public async Task<IActionResult> RecordPartUsed(Guid repairId, RecordPartUsedRequest request)
    {
        var errors = await partValidator.ValidateAsync(request);
        if (!errors.IsValid) return BadRequest(new ApiResponse<object>(400, string.Join(" ", errors.Errors.Select(x => x.ErrorMessage)), null));
        var result = await repairs.RecordPartUsedAsync(repairId, UserId, request);
        return StatusCode(result.StatusCode, new ApiResponse<PartUsedDto?>(result.StatusCode, result.Message, result.Data));
    }

    [HttpPost("generateRepairSuggestions/{repairId:guid}")]
    public async Task<IActionResult> GenerateRepairSuggestions(Guid repairId)
    {
        try
        {
            var result = await repairSuggestions.GenerateSuggestionsAsync(repairId, UserId);
            return StatusCode(result.StatusCode,
                new ApiResponse<RepairSuggestionsDto?>(result.StatusCode, result.Message, result.Data));
        }
        catch (RepairSuggestionGenerationException exception)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new ApiResponse<object>(StatusCodes.Status503ServiceUnavailable, exception.Message, null));
        }
    }

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
