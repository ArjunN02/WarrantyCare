namespace WarrantyCare.Application.RepairSuggestions;

public sealed record RepairSuggestionsDto(
    string IssueSummary,
    IReadOnlyList<string> PossibleCauses,
    IReadOnlyList<string> SuggestedDiagnosticChecks);

public sealed record RepairSuggestionGenerationResult(int StatusCode, string Message, RepairSuggestionsDto? Data);
