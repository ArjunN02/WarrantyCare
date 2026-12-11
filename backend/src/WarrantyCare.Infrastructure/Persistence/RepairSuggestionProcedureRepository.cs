using WarrantyCare.Application.Products;
using WarrantyCare.Application.RepairSuggestions;
using WarrantyCare.Domain.Entities;

namespace WarrantyCare.Infrastructure.Persistence;

public sealed class RepairSuggestionProcedureRepository(CursorProcedureExecutor executor) : IRepairSuggestionProcedures
{
    public async Task<ProcedureResult<RepairCopilotContext?>> GetRepairContextAsync(Guid repairRequestId, Guid technicianId)
    {
        var result = await executor.ExecuteAsync<RepairCopilotContextRow>(
            "CALL sp_get_repair_copilot_context(@p_repair_request_id,@p_technician_id,@p_data,@p_status)", c =>
            {
                c.Parameters.AddWithValue("p_repair_request_id", repairRequestId);
                c.Parameters.AddWithValue("p_technician_id", technicianId);
            });
        var row = result.Data.SingleOrDefault();
        var context = row is null ? null : new RepairCopilotContext(
            row.ProductName, row.Manufacturer, row.ModelNumber, row.IssueCategory, row.CustomerComplaint);
        return new(result.Status.StatusCode, result.Status.Message, context);
    }

    private sealed class RepairCopilotContextRow
    {
        public string ProductName { get; set; } = "";
        public string Manufacturer { get; set; } = "";
        public string ModelNumber { get; set; } = "";
        public string IssueCategory { get; set; } = "";
        public string CustomerComplaint { get; set; } = "";
    }
}
