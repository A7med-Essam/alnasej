using System;
using System.ComponentModel.DataAnnotations;

namespace AlnaseejErp.Domain.DTOs.SP
{
    public class SP_OrderItemsProduced_ByOrderIDDTO
    {
        [Key]
        public int ItemProducedID { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        //public int LineID { get; set; }
        public Single OrderedQuantity { get; set; }
        //public Single ProducedQuantity { get; set; }
    }
}
