namespace FunSlot.Statistics
{
    public static class WinCombinationPrinter
    {
        public static void Print(
            IEnumerable<WinCombinationRecord> winCombinationRecords,
            int spinCount
        )
        {
            List<WinCombinationRecord> sortedRecords = winCombinationRecords
                .OrderByDescending(record => record.TotalWinAmount)
                .ThenBy(record => record.SymbolCode, StringComparer.Ordinal)
                .ThenBy(record => record.MatchedReelCount)
                .ToList();

            Console.WriteLine();
            Console.WriteLine("Win Combination Stats:");
            Console.WriteLine(
                $"{ "Code",-6} { "Name",-20} { "Reels",5} { "Wins",12} { "WinPercentage",14} { "Ways",12} { "WinAmount",12} { "AverageWin",12}"
            );
            Console.WriteLine(new string('-', 102));

            foreach (WinCombinationRecord record in sortedRecords)
            {
                double winRatePercent = spinCount == 0
                    ? 0
                    : (record.WinCount * 100.0) / spinCount;
                double averageWin = record.WinCount == 0
                    ? 0
                    : record.TotalWinAmount / (double)record.WinCount;

                Console.WriteLine(
                    $"{record.SymbolCode,-6} {record.SymbolName,-20} {record.MatchedReelCount,5} {record.WinCount,12:N0} {winRatePercent,13:F4}% {record.TotalWayCount,12:N0} {record.TotalWinAmount,12:N0} {averageWin,12:F4}"
                );
            }
        }
    }
}
