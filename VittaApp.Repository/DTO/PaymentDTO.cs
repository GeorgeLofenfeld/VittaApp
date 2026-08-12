using System;
using System.ComponentModel.DataAnnotations;

namespace VittaApp.Repository.DTO
{
    public class PaymentDTO
    {
        [Display(Name = "Идентификатор")]
        public Guid Id { get; set; }

        [Display(Name = "Номер заказа")]
        public int Order { get; set; }

        [Display(Name = "Номер прихода")]
        public int ArrivalMoney { get; set; }

        [Display(Name = "Сумма платежа")]
        public decimal PaymentSum { get; set; }
    }
}
