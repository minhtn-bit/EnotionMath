using Core.Contracts;
using Core.Domain;
using FunSlot.Core.Domain;

namespace FunSlot.Infrastructure.Payout;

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
        var gridSymbols = grid.Symbols;
        var reelCount = gridSymbols.Length;
        var firstReelMask = CreateFirstReelMask(gridSymbols);
        var symbolCounts = CountSymbolsByReel(gridSymbols, firstReelMask, reelCount);
        return CalculateTotalPayout(
            symbolCounts,
            firstReelMask,
            reelCount,
            stats
        );
    }

    private bool[] CreateFirstReelMask(string[][] gridSymbols)
    {
        var firstReelMask = new bool[symbols.Length];

        foreach (var symbolCode in gridSymbols[0])
        {
            if (string.IsNullOrEmpty(symbolCode))
            {
                continue;
            }

            if (symbolIndexByCode.TryGetValue(symbolCode, out var symbolIndex))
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
        var symbolCounts = new int[symbols.Length * reelCount];

        for (var reelIndex = 0; reelIndex < gridSymbols.Length; reelIndex++)
        {
            var reelRows = gridSymbols[reelIndex];
            for (var rowIndex = 0; rowIndex < reelRows.Length; rowIndex++)
            {
                var symbolCode = reelRows[rowIndex];
                if (string.IsNullOrEmpty(symbolCode))
                {
                    continue;
                }

                if (!symbolIndexByCode.TryGetValue(symbolCode, out var symbolIndex))
                {
                    continue;
                }

                if (!firstReelMask[symbolIndex])
                {
                    continue;
                }

                var countIndex = GetSymbolReelIndex(symbolIndex, reelIndex, reelCount);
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

        for (var symbolIndex = 0; symbolIndex < symbols.Length; symbolIndex++)
        {
            if (!firstReelMask[symbolIndex])
            {
                continue;
            }

            var match = GetConsecutiveMatch(symbolCounts, symbolIndex, reelCount);
            if (match.ReelCount == 0)
            {
                continue;
            }

            var symbol = symbols[symbolIndex];
            if (!TryGetPayout(
                    symbol,
                    match.ReelCount,
                    out var payoutPerWay
                ))
            {
                continue;
            }

            var spinPayout = (long)payoutPerWay * match.Ways;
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
        var ways = 1;
        var matchedReels = 0;

        for (var reelIndex = 0; reelIndex < reelCount; reelIndex++)
        {
            var countIndex = GetSymbolReelIndex(symbolIndex, reelIndex, reelCount);
            var count = symbolCounts[countIndex];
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
        var payoutIndex = reelCount - 1;
        if (payoutIndex >= symbol.Payouts.Length)
        {
            payout = 0;
            return false;
        }

        payout = symbol.Payouts[payoutIndex];
        return payout > 0;
    }
}