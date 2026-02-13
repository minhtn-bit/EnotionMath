using FunSlot.Core.Domain;
using FunSlot.Core.Contracts;

namespace FunSlot.Infrastructure.Reels
{
    public sealed class GridBuilder : IGridBuilder
    {
        private readonly GameDefinition gameDefinition;
        private readonly ISymbolSelector symbolSelector;

        public GridBuilder(
            GameDefinition gameDefinition,
            ISymbolSelector symbolSelector
        )
        {
            this.gameDefinition = gameDefinition;
            this.symbolSelector = symbolSelector;
        }

        public void Fill(Grid grid)
        {
            string[][] symbols = grid.Symbols;
            ReelDefinition[] reels = gameDefinition.Reels;
            string[][] reelSymbols = gameDefinition.ReelSymbols;

            for (int reelIndex = 0; reelIndex < symbols.Length; reelIndex++)
            {
                int[] cumulativeWeights = reels[reelIndex].Weights;
                string[] sourceSymbols = reelSymbols[reelIndex];
                string[] targetRows = symbols[reelIndex];
                FillReel(targetRows, sourceSymbols, cumulativeWeights);
            }
        }

        private void FillReel(
            string[] targetRows,
            string[] sourceSymbols,
            int[] cumulativeWeights
        )
        {
            for (int rowIndex = 0; rowIndex < targetRows.Length; rowIndex++)
            {
                targetRows[rowIndex] = symbolSelector.Select(sourceSymbols, cumulativeWeights);
            }
        }
    }
}
