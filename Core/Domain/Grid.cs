namespace Core.Domain;

public sealed class Grid
{
    public Grid(int[] rows)
    {
        Symbols = new string[rows.Length][];

        for (var reelIndex = 0; reelIndex < rows.Length; reelIndex++)
        {
            var reelRows = new string[rows[reelIndex]];
            Array.Fill(reelRows, string.Empty);
            Symbols[reelIndex] = reelRows;
        }
    }

    public string[][] Symbols { get; }
}