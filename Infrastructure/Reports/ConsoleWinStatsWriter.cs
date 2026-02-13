using FunSlot.Core.Domain;
using FunSlot.Core.Contracts;

namespace FunSlot.Infrastructure.Reports
{
    public sealed class ConsoleWinStatsWriter : IWinStatsWriter
    {
        public void Write(IEnumerable<WinStat> stats, int spins)
        {
            List<WinStat> sorted = stats
                .OrderByDescending(record => record.TotalPayout)
                .ThenBy(record => record.SymbolCode.Value, StringComparer.Ordinal)
                .ThenBy(record => record.ReelCount)
                .ToList();

            Console.WriteLine();
            Console.WriteLine("Win Stats:");
            Console.WriteLine(
                $"{ "SymbolCode",-10} { "Name",-20} { "Reels",5} { "Hits",12} { "HitRate",12} { "Ways",12} { "Payout",12} { "AvgPayout",12}"
            );
            Console.WriteLine(new string('-', 96));

            foreach (WinStat record in sorted)
            {
                double hitRate = spins == 0
                    ? 0
                    : (record.HitCount * 100.0) / spins;
                double avgPayout = record.HitCount == 0
                    ? 0
                    : record.TotalPayout / (double)record.HitCount;

                Console.WriteLine(
                    $"{record.SymbolCode,-10} {record.SymbolName,-20} {record.ReelCount,5} {record.HitCount,12:N0} {hitRate,11:F4}% {record.WayCount,12:N0} {record.TotalPayout,12:N0} {avgPayout,12:F4}"
                );
            }
        }
    }
}
