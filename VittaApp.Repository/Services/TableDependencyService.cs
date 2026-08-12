using System;
using System.Data.SqlClient;

namespace VittaApp.Repository.Services
{
    public class TableDependencyService : ITableDependencyService
    {
        private readonly string _connectionString;
        public event Action OnDataChanged;

        public TableDependencyService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Start()
        {
            // Включаем глобальный прослушиватель инфраструктуры
            SqlDependency.Start(_connectionString);
            RegisterDependency();
        }

        private void RegisterDependency()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string sql = "SELECT ID FROM dbo.Payments";

                using (var command = new SqlCommand(sql, connection))
                {
                    var dependency = new SqlDependency(command);
                    dependency.OnChange += SqlDependency_OnChange;

                    // Обязательно выполняем команду, чтобы SQL Server зафиксировал подписку
                    using (var reader = command.ExecuteReader()) { }
                }
            }
        }

        private void SqlDependency_OnChange(object sender, SqlNotificationEventArgs e)
        {
            var dependency = (SqlDependency)sender;
            dependency.OnChange -= SqlDependency_OnChange;

            // Срабатывает только в случае реального данных
            if (e.Type == SqlNotificationType.Change)
            {
                // Оповещаем внешние слои
                OnDataChanged?.Invoke();
            }

            // Переподписываемся заново, так как уведомление от SqlDependency является одноразовым
            RegisterDependency();
        }

        public void Stop()
        {
            // Отключаем прослушиватель при выходе из приложения
            SqlDependency.Stop(_connectionString);
        }
    }
}