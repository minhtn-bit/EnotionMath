using FunSlot.Core.Domain.ValueObjects;

namespace FunSlot.Core.Domain
{
    public sealed class WinStat
    {
        public WinStat(
            SymbolCode symbolCode,
            string symbolName,
            int reelCount
        )
        {
            SymbolCode = symbolCode;
            SymbolName = symbolName;
            ReelCount = reelCount;
        }

        public SymbolCode SymbolCode { get; }
        public string SymbolName { get; }
        public int ReelCount { get; }
        public long HitCount { get; private set; }
        public long WayCount { get; private set; }
        public long TotalPayout { get; private set; }

        public void Add(long ways, long payout)
        {
            HitCount++;
            WayCount += ways;
            TotalPayout += payout;
        }
    }
}
