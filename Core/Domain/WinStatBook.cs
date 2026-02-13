using FunSlot.Core.Domain.ValueObjects;

namespace FunSlot.Core.Domain
{
    public sealed class WinStatBook
    {
        private readonly record struct WinStatKey(
            SymbolCode SymbolCode,
            int ReelCount
        );

        private readonly Dictionary<WinStatKey, WinStat> records =
            new Dictionary<WinStatKey, WinStat>();

        public void Track(
            SymbolCode symbolCode,
            string symbolName,
            int reelCount,
            int ways,
            long payout
        )
        {
            WinStatKey key = new WinStatKey(symbolCode, reelCount);

            if (!records.TryGetValue(key, out WinStat? record))
            {
                record = new WinStat(
                    symbolCode,
                    symbolName,
                    reelCount
                );
                records.Add(key, record);
            }

            record.Add(ways, payout);
        }

        public IReadOnlyList<WinStat> GetAll()
        {
            return records.Values.ToList();
        }
    }
}
