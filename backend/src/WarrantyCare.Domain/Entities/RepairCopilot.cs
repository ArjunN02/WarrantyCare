namespace WarrantyCare.Domain.Entities;

public sealed record RepairCopilotContext(
    string ProductName,
    string Manufacturer,
    string ModelNumber,
    string IssueCategory,
    string CustomerComplaint);

public sealed record RepairSuggestion(
    string IssueSummary,
    IReadOnlyList<string> PossibleCauses,
    IReadOnlyList<string> SuggestedDiagnosticChecks);
