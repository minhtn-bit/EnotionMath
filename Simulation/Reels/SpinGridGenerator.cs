using FunSlot.Configuration;
using FunSlot.Simulation.Sampling;

namespace FunSlot.Simulation.Reels
{
    public sealed class SpinGridGenerator
    {
        private readonly GameConfiguration gameConfiguration;
        private readonly SymbolSampler symbolSampler;

        public SpinGridGenerator(
            GameConfiguration gameConfiguration,
            SymbolSampler symbolSampler
        )
        {
            this.gameConfiguration = gameConfiguration;
            this.symbolSampler = symbolSampler;
        }

        public string[][] CreateSpinGrid(int[] rowCounts)
        {
            string[][] spinGrid = CreateEmptySpinGrid(rowCounts);

            ReelConfiguration[] reelConfigurations = gameConfiguration.ReelConfigurations;
            string[][] baseReels = gameConfiguration.BaseReel;

            for (int reelIndex = 0; reelIndex < spinGrid.Length; reelIndex++)
            {
                int[] cumulativeWeights = reelConfigurations[reelIndex].CumulativeWeights;
                string[] reelSymbols = baseReels[reelIndex];
                string[] reelSymbolsByRow = spinGrid[reelIndex];

                for (int rowIndex = 0; rowIndex < reelSymbolsByRow.Length; rowIndex++)
                {
                    reelSymbolsByRow[rowIndex] = symbolSampler.SelectSymbol(
                        reelSymbols,
                        cumulativeWeights
                    );
                }
            }

            return spinGrid;
        }

        private static string[][] CreateEmptySpinGrid(int[] rowCounts)
        {
            string[][] spinGrid = new string[rowCounts.Length][];

            for (int reelIndex = 0; reelIndex < rowCounts.Length; reelIndex++)
            {
                string[] reelSymbolsByRow = new string[rowCounts[reelIndex]];
                Array.Fill(reelSymbolsByRow, string.Empty);
                spinGrid[reelIndex] = reelSymbolsByRow;
            }

            return spinGrid;
        }
    }
}
