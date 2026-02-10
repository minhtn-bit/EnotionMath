using FunSlot.Statistics;

namespace FunSlot.Simulation
{
    public sealed class SimulationResult
    {
        public SimulationResult(
            int spinCount,
            long totalWinAmount,
            IReadOnlyList<WinCombinationRecord> winCombinationRecords
        )
        {
            SpinCount = spinCount;
            TotalWinAmount = totalWinAmount;
            WinCombinationRecords = winCombinationRecords;
        }

        public int SpinCount { get; }
        public long TotalWinAmount { get; }
        public IReadOnlyList<WinCombinationRecord> WinCombinationRecords { get; }
        public double AverageWinAmount => SpinCount == 0 ? 0 : TotalWinAmount / (double)SpinCount;
        public double ReturnToPlayerPercent => AverageWinAmount * 100.0;
    }
}
