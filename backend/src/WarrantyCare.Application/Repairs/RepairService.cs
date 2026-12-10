using Mapster;
using WarrantyCare.Application.Products;
using WarrantyCare.Domain.Entities;

namespace WarrantyCare.Application.Repairs;

public sealed class RepairService(IRepairProcedures procedures)
{
    public async Task<ProcedureResult<RepairSummaryDto?>> CreateRequestAsync(Guid customerId, CreateRepairRequest request)
    {
        var result = await procedures.CreateRequestAsync(customerId, request);
        return new(result.StatusCode, result.Message, result.Data?.Adapt<RepairSummaryDto>());
    }

    public async Task<ProcedureResult<IReadOnlyList<RepairSummaryDto>>> GetCustomerRepairsAsync(Guid id)
    {
        var result = await procedures.GetCustomerRepairsAsync(id);
        return new(result.StatusCode, result.Message, result.Data?.Adapt<RepairSummaryDto[]>());
    }

    public async Task<ProcedureResult<IReadOnlyList<RepairSummaryDto>>> GetTechnicianQueueAsync(Guid id)
    {
        var result = await procedures.GetTechnicianQueueAsync(id);
        return new(result.StatusCode, result.Message, result.Data?.Adapt<RepairSummaryDto[]>());
    }

    public async Task<ProcedureResult<RepairSummaryDto?>> AssignRepairAsync(Guid repairId, Guid adminId, Guid technicianId)
    {
        var result = await procedures.AssignRepairAsync(repairId, adminId, technicianId);
        return new(result.StatusCode, result.Message, result.Data?.Adapt<RepairSummaryDto>());
    }

    public async Task<ProcedureResult<RepairDiagnosisDto?>> SaveDiagnosisAsync(Guid id, Guid technicianId, SaveDiagnosisRequest request)
    {
        var result = await procedures.SaveDiagnosisAsync(id, technicianId, request);
        return new(result.StatusCode, result.Message, result.Data?.Adapt<RepairDiagnosisDto>());
    }

    public async Task<ProcedureResult<RepairEstimateDto?>> SubmitEstimateAsync(Guid id, Guid technicianId, SubmitEstimateRequest request)
    {
        var result = await procedures.SubmitEstimateAsync(id, technicianId, request);
        return new(result.StatusCode, result.Message, result.Data?.Adapt<RepairEstimateDto>());
    }

    public async Task<ProcedureResult<RepairEstimateDto?>> RespondToEstimateAsync(Guid id, Guid customerId, bool accept)
    {
        var result = await procedures.RespondToEstimateAsync(id, customerId, accept);
        return new(result.StatusCode, result.Message, result.Data?.Adapt<RepairEstimateDto>());
    }

    public async Task<ProcedureResult<RepairSummaryDto?>> StartRepairAsync(Guid id, Guid technicianId)
    {
        var result = await procedures.StartRepairAsync(id, technicianId);
        return new(result.StatusCode, result.Message, result.Data?.Adapt<RepairSummaryDto>());
    }

    public async Task<ProcedureResult<ServiceReportDto?>> CompleteRepairAsync(Guid id, Guid technicianId, CompleteRepairRequest request)
    {
        var result = await procedures.CompleteRepairAsync(id, technicianId, request);
        return new(result.StatusCode, result.Message, result.Data?.Adapt<ServiceReportDto>());
    }

    public async Task<ProcedureResult<PartUsedDto?>> RecordPartUsedAsync(Guid id, Guid technicianId, RecordPartUsedRequest request)
    {
        var result = await procedures.RecordPartUsedAsync(id, technicianId, request);
        return new(result.StatusCode, result.Message, result.Data?.Adapt<PartUsedDto>());
    }

    public async Task<ProcedureResult<IReadOnlyList<RepairHistoryDto>>> GetHistoryAsync(Guid id, Guid userId, string role)
    {
        var result = await procedures.GetHistoryAsync(id, userId, role);
        var rows = (result.Data ?? Array.Empty<RepairHistory>()).Adapt<RepairHistoryDto[]>();
        return new(result.StatusCode, result.Message, rows);
    }

    public async Task<ProcedureResult<AdminDashboardDto?>> GetAdminDashboardAsync()
    {
        var result = await procedures.GetAdminDashboardAsync();
        var dto = result.Data?.Adapt<AdminDashboardDto>();
        return new(result.StatusCode, result.Message, dto);
    }
}
