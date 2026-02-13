using FunSlot.Core.Domain;

namespace FunSlot.Application
{
    public sealed class SimulationSummary
    {
        public SimulationSummary(
            int spins,
            long totalPayout,
            IReadOnlyList<WinStat> winStats
        )
        {
            Spins = spins;
            TotalPayout = totalPayout;
            WinStats = winStats;
        }

        public int Spins { get; }
        public long TotalPayout { get; }
        public IReadOnlyList<WinStat> WinStats { get; }
        public double AveragePayout => Spins == 0 ? 0 : TotalPayout / (double)Spins;
        public double ReturnToPlayerPercent => AveragePayout * 100.0;
    }
}
