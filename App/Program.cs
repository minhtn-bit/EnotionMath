using FunSlot.Application;
using FunSlot.App.DependencyInjection;
using FunSlot.App.Settings;
using FunSlot.Core.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FunSlot.App
{
    internal static class Program
    {
        private static int Main()
        {
            IConfiguration configuration = CreateConfiguration();

            ServiceCollection services = new ServiceCollection();
            services.AddAppServices(configuration);

            using ServiceProvider provider = services.BuildServiceProvider();

            _ = provider.GetRequiredService<IOptions<AppSettings>>().Value;
            _ = provider.GetRequiredService<IOptions<SimulationOptions>>().Value;

            SimulationService service = provider.GetRequiredService<SimulationService>();
            SimulationRequest request = provider.GetRequiredService<SimulationRequest>();
            SimulationSummary result = service.Simulate(request);

            Console.WriteLine(
                $"Simulation Return To Player ({result.Spins:N0} spins): {result.ReturnToPlayerPercent:F4}%"
            );

            IWinStatsWriter reportWriter = provider.GetRequiredService<IWinStatsWriter>();
            reportWriter.Write(result.WinStats, result.Spins);

            return 0;
        }

        private static IConfiguration CreateConfiguration()
        {
            return new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .AddEnvironmentVariables(prefix: "FUNSLOT_")
                .Build();
        }
    }
}
