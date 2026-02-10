using FunSlot.Configuration;
using FunSlot.Simulation.Payout;
using FunSlot.Simulation.Reels;
using FunSlot.Simulation.Sampling;
using FunSlot.Statistics;

namespace FunSlot.Simulation
{
    public sealed class SlotSimulationRunner
    {
        public SlotSimulationResult Run(SlotGameConfig config, SlotSimulationSettings settings)
        {
            WeightedSymbolSampler sampler = new WeightedSymbolSampler(
                settings.UseQuasiSampling,
                settings.Rows.Sum()
            );

            ReelGridGenerator gridGenerator = new ReelGridGenerator(config, sampler);
            PaylinePayoutEvaluator payoutEvaluator = new PaylinePayoutEvaluator(
                config.Symbols,
                settings.Rows.Length
            );
            WinCombinationStatsCollector statsCollector = new WinCombinationStatsCollector();

            long totalPayout = 0;

            for (int spinIndex = 0; spinIndex < settings.NumberOfSpins; spinIndex++)
            {
                string[][] grid = gridGenerator.GenerateSpinGrid(settings.Rows);
                long spinPayout = payoutEvaluator.CalculateSpinPayout(grid, statsCollector);
                totalPayout += spinPayout;
            }

            return new SlotSimulationResult(
                settings.NumberOfSpins,
                totalPayout,
                statsCollector.GetStatsSnapshot()
            );
        }
    }
}
