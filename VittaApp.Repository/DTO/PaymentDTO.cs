using System;
using System.ComponentModel;

namespace VittaApp.Repository.DTO
{
    public class PaymentDTO
    {
        [DisplayName("Идентификатор")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [DisplayName("Номер заказа")]
        public string Order { get; set; }

        [DisplayName("Номер прихода")]
        public string ArrivalMoney { get; set; }

        [DisplayName("Сумма платежа")]
        public string PaymentSum { get; set; }
    }
}
