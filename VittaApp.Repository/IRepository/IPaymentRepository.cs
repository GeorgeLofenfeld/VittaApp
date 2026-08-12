using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VittaApp.Repository.Entities;

namespace VittaApp.Repository.IRepository
{
    /// <summary>
    /// Репозиторий dbo.Payments
    /// </summary>
    public interface IPaymentRepository
    {
        /// <summary>
        /// Получить все записи 
        /// </summary>
        Task<List<Payment>> GetAllPaymentsAsync(CancellationToken token = default);

        /// <summary>
        /// Вставить новую запись
        /// </summary>
        Task InsertAsync(Payment payment, CancellationToken token = default);

        /// <summary>
        /// Сохранить изменения
        /// </summary>
        Task SaveChangesAsync(CancellationToken token = default);
    }
}
