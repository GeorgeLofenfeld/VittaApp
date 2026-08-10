using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using VittaApp.Services;
using VittaApp.Client;

namespace VitaApp.Client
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

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();

            mainWindow.Show();
        }
    }
}
