using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VittaApp.Repository.Entities;

namespace VittaApp.Repository.IRepository
{
    public interface IPaymentRepository
    {
        Task<List<Payment>> GetAllPaymentsAsync(CancellationToken token = default);
    }
}
