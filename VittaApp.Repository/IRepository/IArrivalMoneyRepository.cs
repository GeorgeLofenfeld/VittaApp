using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VittaApp.Repository.Entities;

namespace VittaApp.Repository.IRepository
{
    /// <summary>
    /// Ррепозиторий dbo.Payments
    /// </summary>
    public interface IArrivalMoneyRepository
    {
        /// <summary>
        /// Получить все записи 
        /// </summary>
        Task<List<ArrivalMoney>> GetAllArrivalMoneysAsync(CancellationToken token = default);
    }
}
