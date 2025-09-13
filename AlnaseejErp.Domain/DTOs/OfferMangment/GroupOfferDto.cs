using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.OfferMangment
{
    public class GroupOfferDto
    {
        public int Id { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int OriginalQuantity { get; set; }
        public int OfferQuantity { get; set; }
        public float OfferTotalValue { get; set; }
        public float OfferPercent { get; set; }
        public bool Active { get; set; }
        
    }
}
