using FunSlot.Configuration;
using FunSlot.Statistics;

namespace FunSlot.Simulation.Payout
{
    public sealed class PaylinePayoutEvaluator
    {
        private readonly SymbolDefinition[] symbols;
        private readonly int reelCount;
        private readonly Dictionary<string, int> symbolIndexByCode;

        public PaylinePayoutEvaluator(SymbolDefinition[] symbols, int reelCount)
        {
            this.symbols = symbols;
            this.reelCount = reelCount;
            symbolIndexByCode = symbols
                .Select((symbol, index) => new { symbol.Code, index })
                .ToDictionary(x => x.Code, x => x.index, StringComparer.Ordinal);
        }

        public long CalculateSpinPayout(
            string[][] grid,
            WinCombinationStatsCollector? statsCollector = null
        )
        {
            bool[] activeSymbols = GetActiveSymbolsFromFirstReel(grid);
            int[] countsBySymbolReel = CountSymbolsByReel(grid, activeSymbols);
            return CalculateTotalPayout(countsBySymbolReel, activeSymbols, statsCollector);
        }

        private bool[] GetActiveSymbolsFromFirstReel(string[][] grid)
        {
            bool[] activeSymbols = new bool[symbols.Length];

            foreach (string symbolCode in grid[0])
            {
                if (string.IsNullOrEmpty(symbolCode))
                {
                    continue;
                }

                if (symbolIndexByCode.TryGetValue(symbolCode, out int symbolIndex))
                {
                    activeSymbols[symbolIndex] = true;
                }
            }

            return activeSymbols;
        }

        private int[] CountSymbolsByReel(string[][] grid, bool[] activeSymbols)
        {
            int[] countsBySymbolReel = new int[symbols.Length * reelCount];

            for (int reelIndex = 0; reelIndex < grid.Length; reelIndex++)
            {
                string[] reel = grid[reelIndex];
                for (int rowIndex = 0; rowIndex < reel.Length; rowIndex++)
                {
                    string symbolCode = reel[rowIndex];
                    if (string.IsNullOrEmpty(symbolCode))
                    {
                        continue;
                    }

                    if (!symbolIndexByCode.TryGetValue(symbolCode, out int symbolIndex))
                    {
                        continue;
                    }

                    if (!activeSymbols[symbolIndex])
                    {
                        continue;
                    }

                    int offset = symbolIndex * reelCount + reelIndex;
                    countsBySymbolReel[offset] += 1;
                }
            }

            return countsBySymbolReel;
        }

        private long CalculateTotalPayout(
            int[] countsBySymbolReel,
            bool[] activeSymbols,
            WinCombinationStatsCollector? statsCollector
        )
        {
            long totalPayout = 0;

            for (int symbolIndex = 0; symbolIndex < symbols.Length; symbolIndex++)
            {
                if (!activeSymbols[symbolIndex])
                {
                    continue;
                }

                int totalWays = 1;
                int matchedReels = 0;
                int offset = symbolIndex * reelCount;

                for (int reelIndex = 0; reelIndex < reelCount; reelIndex++)
                {
                    int countOnReel = countsBySymbolReel[offset + reelIndex];
                    if (countOnReel == 0)
                    {
                        break;
                    }

                    totalWays *= countOnReel;
                    matchedReels++;
                }

                if (matchedReels == 0)
                {
                    continue;
                }

                SymbolDefinition symbol = symbols[symbolIndex];
                int paytableIndex = matchedReels - 1;
                if (paytableIndex >= symbol.Paytable.Length)
                {
                    continue;
                }

                int payPerWay = symbol.Paytable[paytableIndex];
                if (payPerWay <= 0)
                {
                    continue;
                }

                long payout = (long)payPerWay * totalWays;
                totalPayout += payout;

                statsCollector?.RegisterWin(
                    symbol.Code,
                    symbol.Name,
                    matchedReels,
                    totalWays,
                    payout
                );
            }

            return totalPayout;
        }
    }
}
