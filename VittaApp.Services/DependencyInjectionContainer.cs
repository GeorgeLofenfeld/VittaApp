using Microsoft.Extensions.DependencyInjection;
using NLog;
using System;
using System.Configuration;
using System.Reflection;
using VittaApp.Repository;
using VittaApp.Repository.IRepository;
using VittaApp.Repository.Repository;
using VittaApp.Repository.Services;

namespace VittaApp.Services
{
    public static class DependencyInjectionContainer
    {
        public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
        {
            services.AddTransient<ILogger>(provider => LogManager.GetCurrentClassLogger());

            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            #region "Repositories"
            services.AddTransient<DB>();
            services.AddTransient<Func<DB>>(provider => () => provider.GetRequiredService<DB>());
            services.AddTransient<IOrderRepository, OrderRepository>();
            services.AddTransient<IPaymentRepository, PaymentRepository>();
            services.AddTransient<IArrivalMoneyRepository, ArrivalMoneyRepository>();
            #endregion

            #region "Database Notifications"
            string connString = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString;

            if (string.IsNullOrEmpty(connString))
            {
                throw new InvalidOperationException("Строка подключения 'DefaultConnection' не найдена в App.config");
            }

            services.AddSingleton<ITableDependencyService>(provider =>
                new TableDependencyService(connString));
            #endregion

            return services;
        }
    }
}
