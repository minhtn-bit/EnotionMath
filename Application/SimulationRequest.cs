namespace Application;

public sealed record SimulationRequest(
    int[] Rows,
    int Spins,
    bool UseQuasi
);