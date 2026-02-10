using FunSlot.Configuration;
using FunSlot.Simulation.Payout;
using FunSlot.Simulation.Reels;
using FunSlot.Simulation.Sampling;
using FunSlot.Statistics;

namespace FunSlot.Simulation
{
    public sealed class SimulationRunner
    {
        public SimulationResult Run(
            GameConfiguration gameConfiguration,
            SimulationSettings simulationSettings
        )
        {
            SymbolSampler symbolSampler = new SymbolSampler(
                simulationSettings.UseQuasiSequence,
                simulationSettings.RowCounts.Sum()
            );

            SpinGridGenerator spinGridGenerator = new SpinGridGenerator(
                gameConfiguration,
                symbolSampler
            );
            PayoutCalculator payoutCalculator = new PayoutCalculator(
                gameConfiguration.SymbolConfigurations,
                simulationSettings.RowCounts.Length
            );
            WinCombinationCollector winCombinationCollector = new WinCombinationCollector();

            long totalWinAmount = 0;

            for (int spinIndex = 0; spinIndex < simulationSettings.SpinCount; spinIndex++)
            {
                string[][] spinGrid = spinGridGenerator.CreateSpinGrid(
                    simulationSettings.RowCounts
                );
                long spinWinAmount = payoutCalculator.CalculateSpinWinAmount(
                    spinGrid,
                    winCombinationCollector
                );
                totalWinAmount += spinWinAmount;
            }

            return new SimulationResult(
                simulationSettings.SpinCount,
                totalWinAmount,
                winCombinationCollector.GetRecordsSnapshot()
            );
        }
    }
}
