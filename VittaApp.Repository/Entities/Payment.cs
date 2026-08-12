using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VittaApp.Repository.Entities
{
    /// <summary>
    /// Табличная сущность таблицы Платежи
    /// </summary>
    [Table("Payments", Schema = "dbo")]
    public class Payment
    {
        [Key]
        [Column("ID")]
        public Guid Id { get; set; }

        [Column("Order")]
        public int Order { get; set; }

        [Column("ArrivalMoney")]
        public int ArrivalMoney { get; set; }

        [Column("PaymentSum")]
        public decimal PaymentSum { get; set; }
    }
}
