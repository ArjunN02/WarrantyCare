using WarrantyCare.Application.Products;
using WarrantyCare.Application.RepairSuggestions;
using WarrantyCare.Domain.Entities;
using Xunit;

namespace WarrantyCare.Application.Tests;

public sealed class RepairSuggestionServiceTests
{
    [Fact]
    public async Task GeneratesSuggestionsFromTheAssignedRepairProductAndComplaint()
    {
        var repairId = Guid.NewGuid();
        var context = new RepairCopilotContext("Air Fryer 5L", "WarrantyCare",
            "WC-AF-500", "Cooling issue", "The appliance is not cooling after startup.");
        var procedures = new FakeProcedures(new(200, "Repair context loaded.", context));
        var expected = new RepairSuggestion("The Air Fryer 5L is not cooling after startup.",
            ["A restricted airflow path could be affecting cooling."],
            ["Inspect accessible air inlets and outlets for blockage."]);
        var generator = new FakeGenerator(expected);
        var service = new RepairSuggestionService(procedures, generator);

        var result = await service.GenerateSuggestionsAsync(repairId, Guid.NewGuid());

        Assert.Equal(context, generator.ReceivedContext);
        Assert.Equal(expected.IssueSummary, result.Data!.IssueSummary);
        Assert.Equal(expected.PossibleCauses, result.Data.PossibleCauses);
        Assert.Equal(expected.SuggestedDiagnosticChecks, result.Data.SuggestedDiagnosticChecks);
    }

    [Fact]
    public async Task DoesNotCallAiWhenTheProcedureRejectsTheRepairRequest()
    {
        var procedures = new FakeProcedures(new(404, "Assigned repair was not found for this technician.", null));
        var generator = new FakeGenerator(new("", [], []));
        var service = new RepairSuggestionService(procedures, generator);

        var result = await service.GenerateSuggestionsAsync(Guid.NewGuid(), Guid.NewGuid());

        Assert.Equal(404, result.StatusCode);
        Assert.Null(result.Data);
        Assert.Null(generator.ReceivedContext);
    }

    private sealed class FakeGenerator(RepairSuggestion result) : IRepairSuggestionGenerator
    {
        public RepairCopilotContext? ReceivedContext { get; private set; }

        public Task<RepairSuggestion> GenerateAsync(RepairCopilotContext context)
        {
            ReceivedContext = context;
            return Task.FromResult(result);
        }
    }

    private sealed class FakeProcedures(ProcedureResult<RepairCopilotContext?> result) : IRepairSuggestionProcedures
    {
        public Task<ProcedureResult<RepairCopilotContext?>> GetRepairContextAsync(Guid repairRequestId, Guid technicianId)
            => Task.FromResult(result);
    }
}
