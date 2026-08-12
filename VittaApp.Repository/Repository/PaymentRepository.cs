using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading;
using System.Threading.Tasks;
using VittaApp.Repository.Entities;
using VittaApp.Repository.IRepository;

namespace VittaApp.Repository.Repository
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly Func<DB> _contextFactory;

        public PaymentRepository(Func<DB> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Payment>> GetAllPaymentsAsync(CancellationToken token = default)
        {
            using (var context = _contextFactory())
            {
                return await context.Payments.AsNoTracking().ToListAsync();
            }
        }

        public async Task InsertAsync(Payment payment, CancellationToken token = default)
        {
            using (var context = _contextFactory())
            {
                context.Payments.Add(payment);
                await context.SaveChangesAsync(token);
            }
        }

        public async Task SaveChangesAsync(CancellationToken token = default)
        {
            using (var context = _contextFactory())
            {
                await context.SaveChangesAsync(token);
            }
        }
    }
}
