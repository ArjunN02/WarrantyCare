namespace WarrantyCare.Domain.Entities;

public sealed record RepairSummary(Guid Id, Guid RegisteredProductId, string ProductName, string IssueDescription,
    string IssueCategory, string Status, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt, Guid? AssignedTechnicianId,
    Guid? EstimateId = null, decimal? EstimateLabourAmount = null, string? EstimateCurrency = null, string? EstimateDecision = null,
    string? ServiceReportSummary = null, DateTimeOffset? CompletedAt = null);
public sealed record RepairHistory(Guid Id, string? PreviousStatus, string NextStatus, Guid ChangedBy, string Note, DateTimeOffset ChangedAt);
public sealed record RepairDiagnosis(Guid Id, Guid RepairRequestId, string Fault, string Findings, string RecommendedAction, DateTimeOffset CreatedAt);
public sealed record RepairEstimate(Guid Id, Guid RepairRequestId, decimal LabourAmount, string Currency, string Decision, DateTimeOffset SubmittedAt, DateTimeOffset? RespondedAt);
public sealed record ServiceReport(Guid Id, Guid RepairRequestId, string Summary, Guid CompletedBy, DateTimeOffset CompletedAt);
public sealed record RepairPartUsed(Guid Id, Guid RepairRequestId, string PartName, decimal Quantity, decimal UnitCost, DateTimeOffset RecordedAt);
public sealed record DashboardMetric(string Name, int Count);
public sealed record AdminDashboard(int OpenRequests, int AssignedJobs, int OverdueJobs, int CompletedJobs, decimal AverageRepairDays,
    IReadOnlyList<DashboardMetric> CommonIssues, IReadOnlyList<DashboardMetric> MostRepairedModels, IReadOnlyList<RepairSummary> RecentRequests);
