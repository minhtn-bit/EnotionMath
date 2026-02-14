namespace App.Settings;

public sealed class SimulationOptions
{
    public const string SectionName = "Simulation";

    public int[] Rows { get; set; } = [];

    public int Spins { get; set; } = 0;

    public bool UseQuasi { get; set; }
}