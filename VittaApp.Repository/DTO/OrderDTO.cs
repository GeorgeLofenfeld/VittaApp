using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace VittaApp.Repository.DTO
{
    public class OrderDTO
    {
        [DisplayName("Номер")]
        public int Number { get; set; }

        [DisplayName("Дата")]
        public string Date { get; set; }

        [DisplayName("Сумма")]
        public decimal Sum { get; set; }

        [DisplayName("Сумма платежей")]
        public decimal PaymentSum { get; set; }
    }
}
