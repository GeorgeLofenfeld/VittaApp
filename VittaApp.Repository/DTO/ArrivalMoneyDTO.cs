using System;
using System.ComponentModel.DataAnnotations;

namespace VittaApp.Repository.DTO
{
    public class ArrivalMoneyDTO
    {
        [Display(Name = "Номер")]
        public int Number { get; set; }

        [Display(Name = "Дата")]
        public DateTime Date { get; set; }

        [Display(Name = "Сумма")]
        public decimal Sum { get; set; }

        [Display(Name = "Остаток")]
        public decimal Rest { get; set; }
    }
}
