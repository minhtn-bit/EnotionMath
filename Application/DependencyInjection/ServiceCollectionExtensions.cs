using Microsoft.Extensions.DependencyInjection;

namespace FunSlot.Application.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddSingleton<SimulationService>();
            return services;
        }
    }
}
