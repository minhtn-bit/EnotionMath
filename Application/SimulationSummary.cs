using Core.Domain;

namespace Application;

public sealed class SimulationSummary(
    int spins,
    long totalPayout,
    IReadOnlyList<WinStat> winStats)
{
    public int Spins { get; } = spins;
    public long TotalPayout { get; } = totalPayout;
    public IReadOnlyList<WinStat> WinStats { get; } = winStats;
    public double AveragePayout => Spins == 0 ? 0 : TotalPayout / (double)Spins;
    public double ReturnToPlayerPercent => AveragePayout * 100.0;
}