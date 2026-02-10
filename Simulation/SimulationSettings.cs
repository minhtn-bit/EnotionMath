namespace FunSlot.Simulation
{
    public sealed record SimulationSettings(
        int[] RowCounts,
        int SpinCount,
        bool UseQuasiSequence
    );
}
