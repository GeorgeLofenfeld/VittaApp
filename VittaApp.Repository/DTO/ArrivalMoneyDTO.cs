using System;
using System.ComponentModel;

namespace VittaApp.Repository.DTO
{
    public class ArrivalMoneyDTO
    {
        [DisplayName("Номер")]
        public int Number { get; set; }

        [DisplayName("Дата")]
        public string Date { get; set; }

        [DisplayName("Сумма")]
        public decimal Sum { get; set; }

        [DisplayName("Остаток")]
        public decimal Rest { get; set; }
    }
}
