using FunSlot.Core.Contracts;
using FunSlot.Infrastructure.Configuration;
using FunSlot.Infrastructure.Payout;
using FunSlot.Infrastructure.Reels;
using FunSlot.Infrastructure.Reports;
using Microsoft.Extensions.DependencyInjection;

namespace FunSlot.Infrastructure.DependencyInjection
{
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
}
