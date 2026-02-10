namespace FunSlot.Simulation
{
    public sealed record SlotSimulationSettings(
        int[] Rows,
        int NumberOfSpins,
        bool UseQuasiSampling
    );
}
