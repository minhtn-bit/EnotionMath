using Core.Domain;

namespace Core.Contracts;

public interface IWinStatsWriter
{
    void Write(IEnumerable<WinStat> stats, int spins);
}