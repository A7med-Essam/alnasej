using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Quantity
    {
        public int QuantitieId { get; set; }
        public double? Quantitie { get; set; }
        public DateTime? QuantitieDate { get; set; }
        public string QuantitieUser { get; set; }
    }
}
