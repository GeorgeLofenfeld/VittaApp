using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace VittaApp.Repository.DTO
{
    public class PaymentDTO
    {
        [DisplayName("Идентификатор")]
        public Guid Id { get; set; }

        [DisplayName("Номер заказа")]
        public int Order { get; set; }

        [DisplayName("Номер прихода")]
        public int ArrivalMoney { get; set; }

        [DisplayName("Сумма платежа")]
        public decimal PaymentSum { get; set; }
    }
}
