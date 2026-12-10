using System.Text.Json;
using Dapper;
using NpgsqlTypes;
using WarrantyCare.Application.Products;
using WarrantyCare.Application.Repairs;
using WarrantyCare.Domain.Entities;

namespace WarrantyCare.Infrastructure.Persistence;

public sealed class RepairProcedureRepository(CursorProcedureExecutor executor) : IRepairProcedures
{
    public async Task<ProcedureResult<RepairSummary?>> CreateRequestAsync(Guid customerId, CreateRepairRequest request)
    {
        var result = await executor.ExecuteAsync<RepairSummaryRow>("CALL sp_create_repair_request(@p_customer_id,@p_registered_product_id,@p_issue_description,@p_issue_category,@p_data,@p_status)", c =>
        {
            c.Parameters.AddWithValue("p_customer_id", customerId); c.Parameters.AddWithValue("p_registered_product_id", request.RegisteredProductId);
            c.Parameters.AddWithValue("p_issue_description", request.IssueDescription.Trim()); c.Parameters.AddWithValue("p_issue_category", request.IssueCategory.Trim());
        });
        return One(result, Map);
    }

    public async Task<ProcedureResult<IReadOnlyList<RepairSummary>>> GetCustomerRepairsAsync(Guid customerId)
        => List(await executor.ExecuteAsync<RepairSummaryRow>("CALL sp_get_customer_repairs(@p_customer_id,@p_data,@p_status)", c => c.Parameters.AddWithValue("p_customer_id", customerId)));

    public async Task<ProcedureResult<IReadOnlyList<RepairSummary>>> GetTechnicianQueueAsync(Guid technicianId)
        => List(await executor.ExecuteAsync<RepairSummaryRow>("CALL sp_get_technician_queue(@p_technician_id,@p_data,@p_status)", c => c.Parameters.AddWithValue("p_technician_id", technicianId)));

    public async Task<ProcedureResult<RepairSummary?>> AssignRepairAsync(Guid repairId, Guid adminId, Guid technicianId)
    {
        var result = await executor.ExecuteAsync<AssignmentRow>("CALL sp_assign_repair(@p_repair_request_id,@p_admin_id,@p_technician_id,@p_data,@p_status)", c =>
        { c.Parameters.AddWithValue("p_repair_request_id", repairId); c.Parameters.AddWithValue("p_admin_id", adminId); c.Parameters.AddWithValue("p_technician_id", technicianId); });
        var row = result.Data.SingleOrDefault();
        var model = row is null ? null : new RepairSummary(row.Id, Guid.Empty, "", "", "", row.Status, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow, row.AssignedTechnicianId);
        return new(result.Status.StatusCode, result.Status.Message, model);
    }

    public async Task<ProcedureResult<RepairDiagnosis?>> SaveDiagnosisAsync(Guid id, Guid technicianId, SaveDiagnosisRequest request)
    {
        var result = await executor.ExecuteAsync<DiagnosisRow>("CALL sp_save_repair_diagnosis(@p_repair_request_id,@p_technician_id,@p_fault,@p_findings,@p_recommended_action,@p_data,@p_status)", c =>
        { c.Parameters.AddWithValue("p_repair_request_id", id); c.Parameters.AddWithValue("p_technician_id", technicianId); c.Parameters.AddWithValue("p_fault", request.Fault.Trim()); c.Parameters.AddWithValue("p_findings", request.Findings.Trim()); c.Parameters.AddWithValue("p_recommended_action", request.RecommendedAction.Trim()); });
        var row = result.Data.SingleOrDefault();
        return new(result.Status.StatusCode, result.Status.Message, row is null ? null : new(row.Id, row.RepairRequestId, row.Fault, row.Findings, row.RecommendedAction, AsUtc(row.CreatedAt)));
    }

    public async Task<ProcedureResult<RepairEstimate?>> SubmitEstimateAsync(Guid id, Guid technicianId, SubmitEstimateRequest request)
    {
        var result = await executor.ExecuteAsync<SubmittedEstimateRow>("CALL sp_submit_repair_estimate(@p_repair_request_id,@p_technician_id,@p_labour_amount,@p_currency,@p_items,@p_data,@p_status)", c =>
        {
            c.Parameters.AddWithValue("p_repair_request_id", id); c.Parameters.AddWithValue("p_technician_id", technicianId);
            c.Parameters.AddWithValue("p_labour_amount", request.LabourAmount); c.Parameters.AddWithValue("p_currency", request.Currency.ToUpperInvariant());
            c.Parameters.Add("p_items", NpgsqlTypes.NpgsqlDbType.Jsonb).Value = JsonSerializer.Serialize(request.Items, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        });
        var row = result.Data.SingleOrDefault();
        return new(result.Status.StatusCode, result.Status.Message, row is null ? null : new(row.Id, row.RepairRequestId, row.LabourAmount, row.Currency.Trim(), row.Decision, AsUtc(row.SubmittedAt), null));
    }

    public async Task<ProcedureResult<RepairEstimate?>> RespondToEstimateAsync(Guid id, Guid customerId, bool accept)
    {
        var result = await executor.ExecuteAsync<EstimateRow>("CALL sp_respond_to_repair_estimate(@p_repair_request_id,@p_customer_id,@p_accept,@p_data,@p_status)", c =>
        { c.Parameters.AddWithValue("p_repair_request_id", id); c.Parameters.AddWithValue("p_customer_id", customerId); c.Parameters.AddWithValue("p_accept", accept); });
        var row = result.Data.SingleOrDefault();
        return new(result.Status.StatusCode, result.Status.Message, row is null ? null : new(row.Id, row.RepairRequestId, row.LabourAmount, row.Currency.Trim(), row.Decision, AsUtc(row.SubmittedAt), AsUtc(row.RespondedAt)));
    }

    public async Task<ProcedureResult<RepairSummary?>> StartRepairAsync(Guid id, Guid technicianId)
    {
        var result = await executor.ExecuteAsync<SimpleRepairRow>("CALL sp_start_in_warranty_repair(@p_repair_request_id,@p_technician_id,@p_data,@p_status)", c =>
        { c.Parameters.AddWithValue("p_repair_request_id", id); c.Parameters.AddWithValue("p_technician_id", technicianId); });
        var row = result.Data.SingleOrDefault();
        return new(result.Status.StatusCode, result.Status.Message, row is null ? null : new(row.Id, Guid.Empty, "", "", "", row.Status, AsUtc(row.UpdatedAt), AsUtc(row.UpdatedAt), technicianId));
    }

    public async Task<ProcedureResult<ServiceReport?>> CompleteRepairAsync(Guid id, Guid technicianId, CompleteRepairRequest request)
    {
        var result = await executor.ExecuteAsync<ServiceReportRow>("CALL sp_complete_repair(@p_repair_request_id,@p_technician_id,@p_summary,@p_data,@p_status)", c =>
        { c.Parameters.AddWithValue("p_repair_request_id", id); c.Parameters.AddWithValue("p_technician_id", technicianId); c.Parameters.AddWithValue("p_summary", request.Summary.Trim()); });
        var row = result.Data.SingleOrDefault();
        return new(result.Status.StatusCode, result.Status.Message, row is null ? null : new(row.Id, row.RepairRequestId, row.Summary, row.CompletedBy, AsUtc(row.CompletedAt)));
    }

    public async Task<ProcedureResult<RepairPartUsed?>> RecordPartUsedAsync(Guid id, Guid technicianId, RecordPartUsedRequest request)
    {
        var result = await executor.ExecuteAsync<PartUsedRow>("CALL sp_record_repair_part(@p_repair_request_id,@p_technician_id,@p_part_name,@p_quantity,@p_unit_cost,@p_data,@p_status)", c =>
        { c.Parameters.AddWithValue("p_repair_request_id", id); c.Parameters.AddWithValue("p_technician_id", technicianId); c.Parameters.AddWithValue("p_part_name", request.PartName.Trim()); c.Parameters.AddWithValue("p_quantity", request.Quantity); c.Parameters.AddWithValue("p_unit_cost", request.UnitCost); });
        var row = result.Data.SingleOrDefault();
        return new(result.Status.StatusCode, result.Status.Message, row is null ? null : new(row.Id, row.RepairRequestId, row.PartName, row.Quantity, row.UnitCost, AsUtc(row.RecordedAt)));
    }

    public async Task<ProcedureResult<IReadOnlyList<RepairHistory>>> GetHistoryAsync(Guid id, Guid userId, string role)
    {
        var result = await executor.ExecuteAsync<HistoryRow>("CALL sp_get_repair_history(@p_repair_request_id,@p_requesting_user_id,@p_requesting_role,@p_data,@p_status)", c =>
        { c.Parameters.AddWithValue("p_repair_request_id", id); c.Parameters.AddWithValue("p_requesting_user_id", userId); c.Parameters.AddWithValue("p_requesting_role", role); });
        var data = result.Data.Select(x => new RepairHistory(x.Id, x.PreviousStatus, x.NextStatus, x.ChangedBy, x.Note, AsUtc(x.ChangedAt))).ToArray();
        return new(result.Status.StatusCode, result.Status.Message, data);
    }

    public async Task<ProcedureResult<AdminDashboard?>> GetAdminDashboardAsync()
    {
        var result = await executor.ExecuteAsync<DashboardRow>("CALL sp_get_admin_dashboard(@p_data,@p_status)");
        var row = result.Data.SingleOrDefault();
        var recent = row is null ? Array.Empty<RepairSummary>() : JsonSerializer.Deserialize<RepairSummaryJsonRow[]>(row.RecentRequests,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true, PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower })?.Select(Map).ToArray() ?? [];
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
        var commonIssues = row is null ? Array.Empty<DashboardMetric>() : JsonSerializer.Deserialize<DashboardMetric[]>(row.CommonIssues, options) ?? [];
        var models = row is null ? Array.Empty<DashboardMetric>() : JsonSerializer.Deserialize<DashboardMetric[]>(row.MostRepairedModels, options) ?? [];
        var dashboard = row is null ? null : new AdminDashboard(row.OpenRequests, row.AssignedJobs, row.OverdueJobs, row.CompletedJobs, row.AverageRepairDays, commonIssues, models, recent);
        return new(result.Status.StatusCode, result.Status.Message, dashboard);
    }

    private static ProcedureResult<T?> One<TModel, T>(CursorProcedureResult<TModel> result, Func<TModel, T> map) where TModel : class
    { var row = result.Data.SingleOrDefault(); return new(result.Status.StatusCode, result.Status.Message, row is null ? default : map(row)); }
    private static ProcedureResult<IReadOnlyList<RepairSummary>> List(CursorProcedureResult<RepairSummaryRow> result)
        => new(result.Status.StatusCode, result.Status.Message, result.Data.Select(Map).ToArray());
    private static RepairSummary Map(RepairSummaryRow x) => new(x.Id, x.RegisteredProductId, x.ProductName, x.IssueDescription, x.IssueCategory,
        x.Status, AsUtc(x.CreatedAt), AsUtc(x.UpdatedAt), x.AssignedTechnicianId, x.EstimateId, x.EstimateLabourAmount, x.EstimateCurrency, x.EstimateDecision,
        x.ServiceReportSummary, AsUtc(x.CompletedAt));
    private static RepairSummary Map(RepairSummaryJsonRow x) => new(x.Id, x.RegisteredProductId, x.ProductName, x.IssueDescription, x.IssueCategory,
        x.Status, x.CreatedAt, x.UpdatedAt, x.AssignedTechnicianId);
    private static DateTimeOffset AsUtc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    private static DateTimeOffset? AsUtc(DateTime? value) => value.HasValue ? AsUtc(value.Value) : null;

    private sealed class RepairSummaryRow
    {
        public Guid Id { get; set; }
        public Guid RegisteredProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string IssueDescription { get; set; } = "";
        public string IssueCategory { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Guid? AssignedTechnicianId { get; set; }
        public Guid? EstimateId { get; set; }
        public decimal? EstimateLabourAmount { get; set; }
        public string? EstimateCurrency { get; set; }
        public string? EstimateDecision { get; set; }
        public string? ServiceReportSummary { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
    private sealed record RepairSummaryJsonRow(Guid Id, Guid RegisteredProductId, string ProductName, string IssueDescription,
        string IssueCategory, string Status, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt, Guid? AssignedTechnicianId);
    private sealed record AssignmentRow(Guid Id, string Status, Guid? AssignedTechnicianId, Guid? AssignedServiceCentreId);
    private sealed record DiagnosisRow(Guid Id, Guid RepairRequestId, string Fault, string Findings, string RecommendedAction, DateTime CreatedAt);
    private sealed record SubmittedEstimateRow(Guid Id, Guid RepairRequestId, decimal LabourAmount, string Currency, string Decision, DateTime SubmittedAt);
    private sealed record EstimateRow(Guid Id, Guid RepairRequestId, decimal LabourAmount, string Currency, string Decision, DateTime SubmittedAt, DateTime? RespondedAt);
    private sealed record SimpleRepairRow(Guid Id, string Status, DateTime UpdatedAt);
    private sealed record ServiceReportRow(Guid Id, Guid RepairRequestId, string Summary, Guid CompletedBy, DateTime CompletedAt);
    private sealed record PartUsedRow(Guid Id, Guid RepairRequestId, string PartName, decimal Quantity, decimal UnitCost, DateTime RecordedAt);
    private sealed record HistoryRow(Guid Id, string? PreviousStatus, string NextStatus, Guid ChangedBy, string Note, DateTime ChangedAt);
    private sealed record DashboardRow(int OpenRequests, int AssignedJobs, int OverdueJobs, int CompletedJobs, decimal AverageRepairDays,
        string CommonIssues, string MostRepairedModels, string RecentRequests);
    private sealed record DashboardMetricRow(string Name, int Count);
}
