using Microsoft.Extensions.DependencyInjection;
using NLog;

namespace VittaApp.Services
{
    public static class DependencyInjectionContainer
    {
        public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
        {
            services.AddTransient<ILogger>(provider => LogManager.GetCurrentClassLogger());

            return services;
        }
    }
}
