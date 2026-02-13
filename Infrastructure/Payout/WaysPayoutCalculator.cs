using FunSlot.Core.Domain;
using FunSlot.Core.Contracts;

namespace FunSlot.Infrastructure.Payout
{
    public sealed class WaysPayoutCalculator : IPayoutCalculator
    {
        private readonly record struct MatchResult(int ReelCount, int Ways);

        private readonly SymbolDefinition[] symbols;
        private readonly Dictionary<string, int> symbolIndexByCode;

        public WaysPayoutCalculator(GameDefinition gameDefinition)
        {
            symbols = gameDefinition.Symbols;
            symbolIndexByCode = symbols
                .Select((symbol, index) => new { symbol.SymbolCode, index })
                .ToDictionary(x => x.SymbolCode.Value, x => x.index, StringComparer.Ordinal);
        }

        public long Calculate(Grid grid, WinStatBook? stats = null)
        {
            string[][] gridSymbols = grid.Symbols;
            int reelCount = gridSymbols.Length;
            bool[] firstReelMask = CreateFirstReelMask(gridSymbols);
            int[] symbolCounts = CountSymbolsByReel(gridSymbols, firstReelMask, reelCount);
            return CalculateTotalPayout(
                symbolCounts,
                firstReelMask,
                reelCount,
                stats
            );
        }

        private bool[] CreateFirstReelMask(string[][] gridSymbols)
        {
            bool[] firstReelMask = new bool[symbols.Length];

            foreach (string symbolCode in gridSymbols[0])
            {
                if (string.IsNullOrEmpty(symbolCode))
                {
                    continue;
                }

                if (symbolIndexByCode.TryGetValue(symbolCode, out int symbolIndex))
                {
                    firstReelMask[symbolIndex] = true;
                }
            }

            return firstReelMask;
        }

        private int[] CountSymbolsByReel(
            string[][] gridSymbols,
            bool[] firstReelMask,
            int reelCount
        )
        {
            int[] symbolCounts = new int[symbols.Length * reelCount];

            for (int reelIndex = 0; reelIndex < gridSymbols.Length; reelIndex++)
            {
                string[] reelRows = gridSymbols[reelIndex];
                for (int rowIndex = 0; rowIndex < reelRows.Length; rowIndex++)
                {
                    string symbolCode = reelRows[rowIndex];
                    if (string.IsNullOrEmpty(symbolCode))
                    {
                        continue;
                    }

                    if (!symbolIndexByCode.TryGetValue(symbolCode, out int symbolIndex))
                    {
                        continue;
                    }

                    if (!firstReelMask[symbolIndex])
                    {
                        continue;
                    }

                    int countIndex = GetSymbolReelIndex(symbolIndex, reelIndex, reelCount);
                    symbolCounts[countIndex] += 1;
                }
            }

            return symbolCounts;
        }

        private long CalculateTotalPayout(
            int[] symbolCounts,
            bool[] firstReelMask,
            int reelCount,
            WinStatBook? stats
        )
        {
            long totalPayout = 0;

            for (int symbolIndex = 0; symbolIndex < symbols.Length; symbolIndex++)
            {
                if (!firstReelMask[symbolIndex])
                {
                    continue;
                }

                MatchResult match = GetConsecutiveMatch(symbolCounts, symbolIndex, reelCount);
                if (match.ReelCount == 0)
                {
                    continue;
                }

                SymbolDefinition symbol = symbols[symbolIndex];
                if (!TryGetPayout(
                        symbol,
                        match.ReelCount,
                        out int payoutPerWay
                    ))
                {
                    continue;
                }

                long spinPayout = (long)payoutPerWay * match.Ways;
                totalPayout += spinPayout;

                stats?.Track(
                    symbol.SymbolCode,
                    symbol.Name,
                    match.ReelCount,
                    match.Ways,
                    spinPayout
                );
            }

            return totalPayout;
        }

        private static MatchResult GetConsecutiveMatch(
            int[] symbolCounts,
            int symbolIndex,
            int reelCount
        )
        {
            int ways = 1;
            int matchedReels = 0;

            for (int reelIndex = 0; reelIndex < reelCount; reelIndex++)
            {
                int countIndex = GetSymbolReelIndex(symbolIndex, reelIndex, reelCount);
                int count = symbolCounts[countIndex];
                if (count == 0)
                {
                    break;
                }

                ways *= count;
                matchedReels++;
            }

            return new MatchResult(matchedReels, ways);
        }

        private static int GetSymbolReelIndex(int symbolIndex, int reelIndex, int reelCount)
        {
            return (symbolIndex * reelCount) + reelIndex;
        }

        private static bool TryGetPayout(
            SymbolDefinition symbol,
            int reelCount,
            out int payout
        )
        {
            int payoutIndex = reelCount - 1;
            if (payoutIndex >= symbol.Payouts.Length)
            {
                payout = 0;
                return false;
            }

            payout = symbol.Payouts[payoutIndex];
            return payout > 0;
        }
    }
}
