using FunSlot.Configuration;
using FunSlot.Simulation.Sampling;

namespace FunSlot.Simulation.Reels
{
    public sealed class ReelGridGenerator
    {
        private readonly SlotGameConfig config;
        private readonly WeightedSymbolSampler sampler;

        public ReelGridGenerator(SlotGameConfig config, WeightedSymbolSampler sampler)
        {
            this.config = config;
            this.sampler = sampler;
        }

        public string[][] GenerateSpinGrid(int[] rows)
        {
            string[][] grid = CreateEmptyGrid(rows);

            ReelConfig[] reelConfigs = config.ReelConfigs;
            string[][] baseReels = config.BaseReel;

            for (int reelIndex = 0; reelIndex < grid.Length; reelIndex++)
            {
                int[] cumulativeWeights = reelConfigs[reelIndex].CumulativeWeights;
                string[] reelSymbols = baseReels[reelIndex];
                string[] reel = grid[reelIndex];

                for (int rowIndex = 0; rowIndex < reel.Length; rowIndex++)
                {
                    reel[rowIndex] = sampler.NextSymbol(reelSymbols, cumulativeWeights);
                }
            }

            return grid;
        }

        private static string[][] CreateEmptyGrid(int[] rows)
        {
            string[][] grid = new string[rows.Length][];

            for (int reelIndex = 0; reelIndex < rows.Length; reelIndex++)
            {
                string[] reel = new string[rows[reelIndex]];
                Array.Fill(reel, string.Empty);
                grid[reelIndex] = reel;
            }

            return grid;
        }
    }
}
