using Mapster;
using WarrantyCare.Application.Products;
using WarrantyCare.Domain.Entities;

namespace WarrantyCare.Application.RepairSuggestions;

public sealed class RepairSuggestionService(
    IRepairSuggestionProcedures procedures,
    IRepairSuggestionGenerator suggestionGenerator)
{
    public async Task<RepairSuggestionGenerationResult> GenerateSuggestionsAsync(Guid repairRequestId, Guid technicianId)
    {
        var contextResult = await procedures.GetRepairContextAsync(repairRequestId, technicianId);
        if (!contextResult.IsSuccess || contextResult.Data is null)
            return new(contextResult.StatusCode, contextResult.Message, null);

        var suggestion = await suggestionGenerator.GenerateAsync(contextResult.Data);
        return new(contextResult.StatusCode, contextResult.Message, suggestion.Adapt<RepairSuggestionsDto>());
    }
}
