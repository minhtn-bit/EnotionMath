using FunSlot.Core.Domain;

namespace FunSlot.Core.Contracts
{
    public interface IWinStatsWriter
    {
        void Write(IEnumerable<WinStat> stats, int spins);
    }
}
