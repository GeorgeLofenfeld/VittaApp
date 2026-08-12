using System.Data.Entity;
using VittaApp.Repository.Entities;

namespace VittaApp.Repository
{
    public class DB : DbContext
    {
        public DB() : base("name=DefaultConnection")
        {
            Database.SetInitializer<DB>(null);
        }

        #region "DbSet"
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ArrivalMoney> ArrivalMoneys { get; set; }
        public DbSet<Order> Orders { get; set; }
        #endregion
    };
}