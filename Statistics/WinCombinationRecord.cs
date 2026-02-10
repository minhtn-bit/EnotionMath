namespace FunSlot.Statistics
{
    public sealed class WinCombinationRecord
    {
        public WinCombinationRecord(
            string symbolCode,
            string symbolName,
            int matchedReelCount
        )
        {
            SymbolCode = symbolCode;
            SymbolName = symbolName;
            MatchedReelCount = matchedReelCount;
        }

        public string SymbolCode { get; }
        public string SymbolName { get; }
        public int MatchedReelCount { get; }
        public long WinCount { get; private set; }
        public long TotalWayCount { get; private set; }
        public long TotalWinAmount { get; private set; }

        public void AddWin(int wayCount, long winAmount)
        {
            WinCount++;
            TotalWayCount += wayCount;
            TotalWinAmount += winAmount;
        }
    }
}
