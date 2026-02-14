using Core.Contracts;
using Core.Domain;
using FunSlot.Application;
using FunSlot.Core.Domain;

namespace Application;

public sealed class SimulationService(
    IGridBuilder gridBuilder,
    IPayoutCalculator payoutCalculator)
{
    public SimulationSummary Simulate(SimulationRequest request)
    {
        var winStats = new WinStatBook();
        long totalPayout = 0;

        for (var spinIndex = 0; spinIndex < request.Spins; spinIndex++)
        {
            var grid = new Grid(request.Rows);
            gridBuilder.Fill(grid);
            var spinPayout = payoutCalculator.Calculate(grid, winStats);
            totalPayout += spinPayout;
        }

        var summary = new SimulationSummary(
            request.Spins,
            totalPayout,
            winStats.GetAll()
        );

        return summary;
    }
}