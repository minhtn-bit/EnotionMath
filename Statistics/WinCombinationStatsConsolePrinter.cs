namespace FunSlot.Statistics
{
    public static class WinCombinationStatsConsolePrinter
    {
        public static void Print(IEnumerable<WinCombinationStat> stats, int numberOfSpins)
        {
            List<WinCombinationStat> sortedStats = stats
                .OrderByDescending(s => s.TotalPayout)
                .ThenBy(s => s.SymbolCode, StringComparer.Ordinal)
                .ThenBy(s => s.MatchedReels)
                .ToList();

            Console.WriteLine();
            Console.WriteLine("Win Combination Stats:");
            Console.WriteLine(
                $"{ "Code",-6} { "Name",-20} { "Reels",5} { "Hits",12} { "HitRate%",10} { "Ways",12} { "Payout",12} { "Avg/Hit",12}"
            );
            Console.WriteLine(new string('-', 98));

            foreach (WinCombinationStat stat in sortedStats)
            {
                double hitRatePercent = numberOfSpins == 0
                    ? 0
                    : (stat.HitCount * 100.0) / numberOfSpins;
                double avgPayoutPerHit = stat.HitCount == 0
                    ? 0
                    : stat.TotalPayout / (double)stat.HitCount;

                Console.WriteLine(
                    $"{stat.SymbolCode,-6} {stat.SymbolName,-20} {stat.MatchedReels,5} {stat.HitCount,12:N0} {hitRatePercent,9:F4}% {stat.TotalWays,12:N0} {stat.TotalPayout,12:N0} {avgPayoutPerHit,12:F4}"
                );
            }
        }
    }
}
