using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VittaApp.Repository.Entities
{
    [Table("Orders", Schema = "dbo")]
    public class Order
    {
        [Key]
        [Column("Number")]
        public int Number { get; set; }

        [Column("Date")]
        public DateTime Date { get; set; }

        [Column("Sum")]
        public decimal Sum { get; set; }

        [Column("PaymentSum")]
        public decimal PaymentSum { get; set; }
    }
}
