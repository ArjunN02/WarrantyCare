using WarrantyCare.Application.Products;
using WarrantyCare.Domain.Entities;

namespace WarrantyCare.Application.RepairSuggestions;

public interface IRepairSuggestionProcedures
{
    Task<ProcedureResult<RepairCopilotContext?>> GetRepairContextAsync(Guid repairRequestId, Guid technicianId);
}

public interface IRepairSuggestionGenerator
{
    Task<RepairSuggestion> GenerateAsync(RepairCopilotContext context);
}

public sealed class RepairSuggestionGenerationException(string message, Exception? innerException = null)
    : Exception(message, innerException);
