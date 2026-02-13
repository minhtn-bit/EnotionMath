namespace FunSlot.Core.Domain
{
    public sealed class Grid
    {
        public Grid(int[] rows)
        {
            Symbols = new string[rows.Length][];

            for (int reelIndex = 0; reelIndex < rows.Length; reelIndex++)
            {
                string[] reelRows = new string[rows[reelIndex]];
                Array.Fill(reelRows, string.Empty);
                Symbols[reelIndex] = reelRows;
            }
        }

        public string[][] Symbols { get; }
    }
}
