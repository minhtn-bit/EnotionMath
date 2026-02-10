namespace FunSlot.Statistics
{
    public sealed class WinCombinationStatsCollector
    {
        private readonly Dictionary<string, WinCombinationStat> statsByKey =
            new Dictionary<string, WinCombinationStat>(StringComparer.Ordinal);

        public void RegisterWin(
            string symbolCode,
            string symbolName,
            int matchedReels,
            int totalWays,
            long payout
        )
        {
            string key = string.Concat(symbolCode, "|", matchedReels.ToString());

            if (!statsByKey.TryGetValue(key, out WinCombinationStat? stat))
            {
                stat = new WinCombinationStat(symbolCode, symbolName, matchedReels);
                statsByKey.Add(key, stat);
            }

            stat.AddHit(totalWays, payout);
        }

        public IReadOnlyList<WinCombinationStat> GetStatsSnapshot()
        {
            return statsByKey.Values.ToList();
        }
    }
}
