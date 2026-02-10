using FunSlot.Configuration;
using FunSlot.Simulation;
using FunSlot.Statistics;

namespace FunSlot
{
    internal static class Program
    {
        private const string ConfigFileName = "data.json";
        private static readonly SlotSimulationSettings SimulationSettings = new(
            Rows: new[] { 3, 3, 3, 3, 3 },
            NumberOfSpins: 1_000_000,
            UseQuasiSampling: true
        );

        private static void Main()
        {
            SlotGameConfig config = SlotGameConfigLoader.LoadFromFile(ConfigFileName);

            SlotSimulationRunner simulationRunner = new SlotSimulationRunner();
            SlotSimulationResult result = simulationRunner.Run(config, SimulationSettings);

            Console.WriteLine(
                $"Simulation RTP ({result.NumberOfSpins:N0} spins): {result.RtpPercent:F4}%"
            );
            WinCombinationStatsConsolePrinter.Print(result.WinCombinationStats, result.NumberOfSpins);
        }
    }
}
