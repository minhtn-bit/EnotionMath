using FunSlot.Application;
using FunSlot.Application.DependencyInjection;
using FunSlot.App.Settings;
using FunSlot.Core.Contracts;
using FunSlot.Core.Domain;
using FunSlot.Infrastructure.DependencyInjection;
using FunSlot.Infrastructure.Sampling;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FunSlot.App.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAppServices(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            AddOptions(services, configuration);
            AddRuntimeFactories(services);

            services.AddInfrastructureServices();
            services.AddApplicationServices();

            return services;
        }

        private static void AddOptions(IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<AppSettings>()
                .Bind(configuration.GetSection(AppSettings.SectionName));

            services.AddOptions<SimulationOptions>()
                .Bind(configuration.GetSection(SimulationOptions.SectionName));
        }

        private static void AddRuntimeFactories(IServiceCollection services)
        {
            services.AddSingleton(CreateSimulationRequest);
            services.AddSingleton(CreateGameDefinition);
            services.AddSingleton<ISymbolSelector>(CreateSymbolSelector);
        }

        private static SimulationRequest CreateSimulationRequest(IServiceProvider provider)
        {
            SimulationOptions options = provider.GetRequiredService<IOptions<SimulationOptions>>().Value;
            return new SimulationRequest(options.Rows, options.Spins, options.UseQuasi);
        }

        private static GameDefinition CreateGameDefinition(IServiceProvider provider)
        {
            AppSettings options = provider.GetRequiredService<IOptions<AppSettings>>().Value;
            return provider.GetRequiredService<IGameDefinitionSource>().Load(options.DataFile);
        }

        private static ISymbolSelector CreateSymbolSelector(IServiceProvider provider)
        {
            SimulationRequest settings = provider.GetRequiredService<SimulationRequest>();
            return new WeightedSymbolSelector(settings.UseQuasi, settings.Rows.Sum());
        }
    }
}
