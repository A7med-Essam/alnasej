using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewmanCompareItemProduced
    {
        public int OrderId { get; set; }
        public DateTime FDate { get; set; }
        public int ItemProducedId { get; set; }
        public float FQuantity { get; set; }
        public float FQuantityProduced { get; set; }
        public float FQuantityRejected { get; set; }
        public float? DiffQ { get; set; }
        public float? DiffPerc { get; set; }
        public int StatusId { get; set; }
    }
}
