using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading;
using System.Threading.Tasks;
using VittaApp.Repository.Entities;
using VittaApp.Repository.IRepository;

namespace VittaApp.Repository.Repository
{
    public class ArrivalMoneyRepository : IArrivalMoneyRepository
    {
        private readonly Func<DB> _contextFactory;

        public ArrivalMoneyRepository(Func<DB> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<ArrivalMoney>> GetAllArrivalMoneysAsync(CancellationToken token = default)
        {
            using (var context = _contextFactory())
            {
                return await context.ArrivalMoneys.AsNoTracking().ToListAsync();
            }
        }
    }
}
