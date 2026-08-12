using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VittaApp.Repository.Entities;

namespace VittaApp.Repository.IRepository
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllOrdersAsync(CancellationToken token = default);
    }
}
