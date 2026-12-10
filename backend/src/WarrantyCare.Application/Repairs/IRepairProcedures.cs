using WarrantyCare.Application.Products;
using WarrantyCare.Domain.Entities;

namespace WarrantyCare.Application.Repairs;

public interface IRepairProcedures
{
    Task<ProcedureResult<RepairSummary?>> CreateRequestAsync(Guid customerId, CreateRepairRequest request);
    Task<ProcedureResult<IReadOnlyList<RepairSummary>>> GetCustomerRepairsAsync(Guid customerId);
    Task<ProcedureResult<IReadOnlyList<RepairSummary>>> GetTechnicianQueueAsync(Guid technicianId);
    Task<ProcedureResult<RepairSummary?>> AssignRepairAsync(Guid repairId, Guid adminId, Guid technicianId);
    Task<ProcedureResult<RepairDiagnosis?>> SaveDiagnosisAsync(Guid repairId, Guid technicianId, SaveDiagnosisRequest request);
    Task<ProcedureResult<RepairEstimate?>> SubmitEstimateAsync(Guid repairId, Guid technicianId, SubmitEstimateRequest request);
    Task<ProcedureResult<RepairEstimate?>> RespondToEstimateAsync(Guid repairId, Guid customerId, bool accept);
    Task<ProcedureResult<RepairSummary?>> StartRepairAsync(Guid repairId, Guid technicianId);
    Task<ProcedureResult<ServiceReport?>> CompleteRepairAsync(Guid repairId, Guid technicianId, CompleteRepairRequest request);
    Task<ProcedureResult<RepairPartUsed?>> RecordPartUsedAsync(Guid repairId, Guid technicianId, RecordPartUsedRequest request);
    Task<ProcedureResult<IReadOnlyList<RepairHistory>>> GetHistoryAsync(Guid repairId, Guid userId, string role);
    Task<ProcedureResult<AdminDashboard?>> GetAdminDashboardAsync();
}
