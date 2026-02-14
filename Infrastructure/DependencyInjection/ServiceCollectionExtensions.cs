using Core.Contracts;
using FunSlot.Infrastructure.Payout;
using Infrastructure.Configuration;
using Infrastructure.Reels;
using Infrastructure.Reports;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddSingleton<IGameDefinitionSource, JsonGameDefinitionSource>();
        services.AddSingleton<IGridBuilder, GridBuilder>();
        services.AddSingleton<IPayoutCalculator, WaysPayoutCalculator>();
        services.AddSingleton<IWinStatsWriter, ConsoleWinStatsWriter>();
        return services;
    }
}