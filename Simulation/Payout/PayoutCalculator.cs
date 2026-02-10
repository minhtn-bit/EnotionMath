using FunSlot.Configuration;
using FunSlot.Statistics;

namespace FunSlot.Simulation.Payout
{
    public sealed class PayoutCalculator
    {
        private readonly SymbolConfiguration[] symbolConfigurations;
        private readonly int reelTotalCount;
        private readonly Dictionary<string, int> symbolPositionByCode;

        public PayoutCalculator(
            SymbolConfiguration[] symbolConfigurations,
            int reelTotalCount
        )
        {
            this.symbolConfigurations = symbolConfigurations;
            this.reelTotalCount = reelTotalCount;
            symbolPositionByCode = symbolConfigurations
                .Select((symbol, index) => new { symbol.Code, index })
                .ToDictionary(x => x.Code, x => x.index, StringComparer.Ordinal);
        }

        public long CalculateSpinWinAmount(
            string[][] spinGrid,
            WinCombinationCollector? winCombinationCollector = null
        )
        {
            bool[] eligibleSymbols = GetEligibleSymbolsFromFirstReel(spinGrid);
            int[] symbolCountsPerReel = CountEligibleSymbolsPerReel(spinGrid, eligibleSymbols);
            return CalculateTotalWinAmount(
                symbolCountsPerReel,
                eligibleSymbols,
                winCombinationCollector
            );
        }

        private bool[] GetEligibleSymbolsFromFirstReel(string[][] spinGrid)
        {
            bool[] eligibleSymbols = new bool[symbolConfigurations.Length];

            foreach (string symbolCode in spinGrid[0])
            {
                if (string.IsNullOrEmpty(symbolCode))
                {
                    continue;
                }

                if (symbolPositionByCode.TryGetValue(symbolCode, out int symbolPosition))
                {
                    eligibleSymbols[symbolPosition] = true;
                }
            }

            return eligibleSymbols;
        }

        private int[] CountEligibleSymbolsPerReel(
            string[][] spinGrid,
            bool[] eligibleSymbols
        )
        {
            int[] symbolCountsPerReel = new int[symbolConfigurations.Length * reelTotalCount];

            for (int reelIndex = 0; reelIndex < spinGrid.Length; reelIndex++)
            {
                string[] reelSymbolsByRow = spinGrid[reelIndex];
                for (int rowIndex = 0; rowIndex < reelSymbolsByRow.Length; rowIndex++)
                {
                    string symbolCode = reelSymbolsByRow[rowIndex];
                    if (string.IsNullOrEmpty(symbolCode))
                    {
                        continue;
                    }

                    if (!symbolPositionByCode.TryGetValue(symbolCode, out int symbolPosition))
                    {
                        continue;
                    }

                    if (!eligibleSymbols[symbolPosition])
                    {
                        continue;
                    }

                    int offset = symbolPosition * reelTotalCount + reelIndex;
                    symbolCountsPerReel[offset] += 1;
                }
            }

            return symbolCountsPerReel;
        }

        private long CalculateTotalWinAmount(
            int[] symbolCountsPerReel,
            bool[] eligibleSymbols,
            WinCombinationCollector? winCombinationCollector
        )
        {
            long totalWinAmount = 0;

            for (int symbolPosition = 0; symbolPosition < symbolConfigurations.Length; symbolPosition++)
            {
                if (!eligibleSymbols[symbolPosition])
                {
                    continue;
                }

                int winningWayCount = 1;
                int matchedReelCount = 0;
                int offset = symbolPosition * reelTotalCount;

                for (int reelIndex = 0; reelIndex < reelTotalCount; reelIndex++)
                {
                    int countOnReel = symbolCountsPerReel[offset + reelIndex];
                    if (countOnReel == 0)
                    {
                        break;
                    }

                    winningWayCount *= countOnReel;
                    matchedReelCount++;
                }

                if (matchedReelCount == 0)
                {
                    continue;
                }

                SymbolConfiguration symbolConfiguration = symbolConfigurations[symbolPosition];
                int payoutIndex = matchedReelCount - 1;
                if (payoutIndex >= symbolConfiguration.PayoutByReelCount.Length)
                {
                    continue;
                }

                int winAmountPerWay = symbolConfiguration.PayoutByReelCount[payoutIndex];
                if (winAmountPerWay <= 0)
                {
                    continue;
                }

                long winAmount = (long)winAmountPerWay * winningWayCount;
                totalWinAmount += winAmount;

                winCombinationCollector?.RecordWin(
                    symbolConfiguration.Code,
                    symbolConfiguration.Name,
                    matchedReelCount,
                    winningWayCount,
                    winAmount
                );
            }

            return totalWinAmount;
        }
    }
}
