using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using VittaApp.Repository.Services;
using VittaApp.Services;

namespace VittaApp.Client
{
    public partial class App : Application
    {
        private IServiceProvider _serviceProvider;

        public App()
        {
            var services = new ServiceCollection();

            services.RegisterApplicationServices();

            // Тут регистрация только того, что относится к UI
            services.AddTransient<MainWindow>();

            _serviceProvider = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Извлекаем службу уведомлений из контейнера и запускаем Service Broker
            var sqlService = _serviceProvider.GetRequiredService<ITableDependencyService>();
            sqlService.Start();

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            // Гарантированно отключаем SqlDependency при закрытии приложения
            var sqlService = _serviceProvider?.GetService<ITableDependencyService>();
            sqlService?.Stop();

            base.OnExit(e);
        }
    }
}
