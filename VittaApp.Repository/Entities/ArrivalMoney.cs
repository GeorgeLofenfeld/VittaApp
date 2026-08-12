using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VittaApp.Repository.Entities
{
    /// <summary>
    /// Табличная сущность таблицы Приход
    /// </summary>
    [Table("ArrivalMoney", Schema = "dbo")]
    public class ArrivalMoney
    {
        [Key]
        [Column("Number")]
        public int Number { get; set; }

        [Column("Date")]
        public DateTime Date { get; set; }

        [Column("Sum")]
        public decimal Sum { get; set; }

        [Column("Rest")]
        public decimal Rest { get; set; }
    }
}
