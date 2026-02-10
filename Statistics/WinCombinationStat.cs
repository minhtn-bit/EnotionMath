namespace FunSlot.Statistics
{
    public sealed class WinCombinationStat
    {
        public WinCombinationStat(string symbolCode, string symbolName, int matchedReels)
        {
            SymbolCode = symbolCode;
            SymbolName = symbolName;
            MatchedReels = matchedReels;
        }

        public string SymbolCode { get; }
        public string SymbolName { get; }
        public int MatchedReels { get; }
        public long HitCount { get; private set; }
        public long TotalWays { get; private set; }
        public long TotalPayout { get; private set; }

        public void AddHit(int ways, long payout)
        {
            HitCount++;
            TotalWays += ways;
            TotalPayout += payout;
        }
    }
}
