using System.ComponentModel;

namespace VittaApp.Repository.DTO
{
    public class ArrivalMoneyDTO 
    {
        [DisplayName("Номер")]
        public string Number { get; set; }

        [DisplayName("Дата")]
        public string Date { get; set; }

        [DisplayName("Сумма")]
        public string Sum { get; set; }

        [DisplayName("Остаток")]
        public string Rest { get; set; }
    }
}
