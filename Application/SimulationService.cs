using FunSlot.Core.Contracts;
using FunSlot.Core.Domain;

namespace FunSlot.Application
{
    public sealed class SimulationService
    {
        private readonly IGridBuilder gridBuilder;
        private readonly IPayoutCalculator payoutCalculator;

        public SimulationService(
            IGridBuilder gridBuilder,
            IPayoutCalculator payoutCalculator
        )
        {
            this.gridBuilder = gridBuilder;
            this.payoutCalculator = payoutCalculator;
        }

        public SimulationSummary Simulate(SimulationRequest request)
        {
            WinStatBook winStats = new WinStatBook();
            long totalPayout = 0;

            for (int spinIndex = 0; spinIndex < request.Spins; spinIndex++)
            {
                Grid grid = new Grid(request.Rows);
                gridBuilder.Fill(grid);
                long spinPayout = payoutCalculator.Calculate(grid, winStats);
                totalPayout += spinPayout;
            }

            SimulationSummary summary = new SimulationSummary(
                request.Spins,
                totalPayout,
                winStats.GetAll()
            );

            return summary;
        }
    }
}
