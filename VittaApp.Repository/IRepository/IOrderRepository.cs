using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VittaApp.Repository.Entities;

namespace VittaApp.Repository.IRepository
{
    /// <summary>
    /// Ррепозиторий dbo.Orders
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// Получить все записи 
        /// </summary>
        Task<List<Order>> GetAllOrdersAsync(CancellationToken token = default);
    }
}
