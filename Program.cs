using FunSlot.Configuration;
using FunSlot.Simulation;
using FunSlot.Statistics;

namespace FunSlot
{
    internal static class Program
    {
        private const string ConfigurationFileName = "data.json";
        private static readonly SimulationSettings DefaultSimulationSettings = new(
            RowCounts: new[] { 3, 3, 3, 3, 3 },
            SpinCount: 1_000_000,
            UseQuasiSequence: true
        );

        private static void Main()
        {
            GameConfiguration gameConfiguration =
                GameConfigurationLoader.LoadFromFile(ConfigurationFileName);

            SimulationRunner simulationRunner = new SimulationRunner();
            SimulationResult simulationResult = simulationRunner.Run(
                gameConfiguration,
                DefaultSimulationSettings
            );

            Console.WriteLine(
                $"Simulation Return To Player ({simulationResult.SpinCount:N0} spins): " +
                $"{simulationResult.ReturnToPlayerPercent:F4}%"
            );
            WinCombinationPrinter.Print(
                simulationResult.WinCombinationRecords,
                simulationResult.SpinCount
            );
        }
    }
}
