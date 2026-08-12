using System;

namespace VittaApp.Repository.Services
{
    /// <summary>
    /// Сервис для подписки на событие обновления данных в БД
    /// </summary>
    public interface ITableDependencyService
    {
        event Action OnDataChanged;
        void Start();
        void Stop();
    }
}