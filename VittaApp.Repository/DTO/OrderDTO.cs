using System.ComponentModel;

namespace VittaApp.Repository.DTO
{
    public class OrderDTO
    {
        [DisplayName("Номер")]
        public string Number { get; set; }

        [DisplayName("Дата")]
        public string Date { get; set; }

        [DisplayName("Сумма")]
        public string Sum { get; set; }

        [DisplayName("Сумма платежей")]
        public string PaymentSum { get; set; }
    }
}
