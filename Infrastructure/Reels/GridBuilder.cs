using Core.Contracts;
using Core.Domain;

namespace Infrastructure.Reels;

public sealed class GridBuilder(
    GameDefinition gameDefinition,
    ISymbolSelector symbolSelector)
    : IGridBuilder
{
    public void Fill(Grid grid)
    {
        var symbols = grid.Symbols;
        var reels = gameDefinition.Reels;
        var reelSymbols = gameDefinition.ReelSymbols;

        for (var reelIndex = 0; reelIndex < symbols.Length; reelIndex++)
        {
            var cumulativeWeights = reels[reelIndex].Weights;
            var sourceSymbols = reelSymbols[reelIndex];
            var targetRows = symbols[reelIndex];
            FillReel(targetRows, sourceSymbols, cumulativeWeights);
        }
    }

    private void FillReel(
        string[] targetRows,
        string[] sourceSymbols,
        int[] cumulativeWeights
    )
    {
        for (var rowIndex = 0; rowIndex < targetRows.Length; rowIndex++)
        {
            targetRows[rowIndex] = symbolSelector.Select(sourceSymbols, cumulativeWeights);
        }
    }
}