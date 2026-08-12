using System;
using System.ComponentModel.DataAnnotations;

namespace VittaApp.Repository.DTO
{
    public class OrderDTO
    {
        [Display(Name = "Номер")]
        public int Number { get; set; }

        [Display(Name = "Дата")]
        public DateTime Date { get; set; }

        [Display(Name = "Сумма")]
        public decimal Sum { get; set; }

        [Display(Name = "Сумма платежей")]
        public decimal PaymentSum { get; set; }
    }
}
