using FunSlot.Statistics;

namespace FunSlot.Simulation
{
    public sealed class SlotSimulationResult
    {
        public SlotSimulationResult(
            int numberOfSpins,
            long totalPayout,
            IReadOnlyList<WinCombinationStat> winCombinationStats
        )
        {
            NumberOfSpins = numberOfSpins;
            TotalPayout = totalPayout;
            WinCombinationStats = winCombinationStats;
        }

        public int NumberOfSpins { get; }
        public long TotalPayout { get; }
        public IReadOnlyList<WinCombinationStat> WinCombinationStats { get; }
        public double AveragePayout => NumberOfSpins == 0 ? 0 : TotalPayout / (double)NumberOfSpins;
        public double RtpPercent => AveragePayout * 100.0;
    }
}
