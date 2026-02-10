namespace FunSlot.Statistics
{
    public sealed class WinCombinationCollector
    {
        private readonly Dictionary<string, WinCombinationRecord> recordsByKey =
            new Dictionary<string, WinCombinationRecord>(StringComparer.Ordinal);

        public void RecordWin(
            string symbolCode,
            string symbolName,
            int matchedReelCount,
            int wayCount,
            long winAmount
        )
        {
            string key = string.Concat(symbolCode, "|", matchedReelCount.ToString());

            if (!recordsByKey.TryGetValue(key, out WinCombinationRecord? winCombinationRecord))
            {
                winCombinationRecord = new WinCombinationRecord(
                    symbolCode,
                    symbolName,
                    matchedReelCount
                );
                recordsByKey.Add(key, winCombinationRecord);
            }

            winCombinationRecord.AddWin(wayCount, winAmount);
        }

        public IReadOnlyList<WinCombinationRecord> GetRecordsSnapshot()
        {
            return recordsByKey.Values.ToList();
        }
    }
}
