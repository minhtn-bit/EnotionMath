using System;
using App.DependencyInjection;
using App.Settings;
using Application;
using Core.Contracts;
using FunSlot.Application;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace App;

internal static class Program
{
    private static int Main()
    {
        var configuration = CreateConfiguration();

        var services = new ServiceCollection();
        services.AddAppServices(configuration);

        using var provider = services.BuildServiceProvider();

        _ = provider.GetRequiredService<IOptions<AppSettings>>().Value;
        _ = provider.GetRequiredService<IOptions<SimulationOptions>>().Value;

        var service = provider.GetRequiredService<SimulationService>();
        var request = provider.GetRequiredService<SimulationRequest>();
        var result = service.Simulate(request);

        Console.WriteLine(
            $"Simulation Return To Player ({result.Spins:N0} spins): {result.ReturnToPlayerPercent:F4}%"
        );

        var reportWriter = provider.GetRequiredService<IWinStatsWriter>();
        reportWriter.Write(result.WinStats, result.Spins);

        return 0;
    }

    private static IConfiguration CreateConfiguration()
    {
        return new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddEnvironmentVariables(prefix: "FUN-SLOT_")
            .Build();
    }
}