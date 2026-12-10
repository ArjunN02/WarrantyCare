namespace WarrantyCare.Application.Repairs;

public sealed record CreateRepairRequest(Guid RegisteredProductId, string IssueDescription, string IssueCategory);
public sealed record SaveDiagnosisRequest(string Fault, string Findings, string RecommendedAction);
public sealed record EstimateItemRequest(string Description, decimal Quantity, decimal UnitPrice);
public sealed record SubmitEstimateRequest(decimal LabourAmount, string Currency, IReadOnlyList<EstimateItemRequest> Items);
public sealed record CompleteRepairRequest(string Summary);
public sealed record RecordPartUsedRequest(string PartName, decimal Quantity, decimal UnitCost);
public sealed record PartUsedDto(Guid Id, Guid RepairRequestId, string PartName, decimal Quantity, decimal UnitCost, DateTimeOffset RecordedAt);
public sealed record RepairSummaryDto(Guid Id, Guid RegisteredProductId, string ProductName, string IssueDescription, string IssueCategory,
    string Status, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt, Guid? AssignedTechnicianId, Guid? EstimateId,
    decimal? EstimateLabourAmount, string? EstimateCurrency, string? EstimateDecision, string? ServiceReportSummary, DateTimeOffset? CompletedAt);
public sealed record RepairHistoryDto(Guid Id, string? PreviousStatus, string NextStatus, Guid ChangedBy, string Note, DateTimeOffset ChangedAt);
public sealed record RepairDiagnosisDto(Guid Id, Guid RepairRequestId, string Fault, string Findings, string RecommendedAction, DateTimeOffset CreatedAt);
public sealed record RepairEstimateDto(Guid Id, Guid RepairRequestId, decimal LabourAmount, string Currency, string Decision, DateTimeOffset SubmittedAt, DateTimeOffset? RespondedAt);
public sealed record ServiceReportDto(Guid Id, Guid RepairRequestId, string Summary, Guid CompletedBy, DateTimeOffset CompletedAt);
public sealed record DashboardMetricDto(string Name, int Count);
public sealed record AdminDashboardDto(int OpenRequests, int AssignedJobs, int OverdueJobs, int CompletedJobs, decimal AverageRepairDays,
    IReadOnlyList<DashboardMetricDto> CommonIssues, IReadOnlyList<DashboardMetricDto> MostRepairedModels, IReadOnlyList<RepairSummaryDto> RecentRequests);
