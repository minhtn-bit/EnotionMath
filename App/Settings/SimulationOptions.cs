namespace FunSlot.App.Settings
{
    public sealed class SimulationOptions
    {
        public const string SectionName = "Simulation";

        public int[] Rows { get; set; } = Array.Empty<int>();

        public int Spins { get; set; } = 0;

        public bool UseQuasi { get; set; }
    }
}
