using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwTotalPurchase
    {
        public int FSupId { get; set; }
        public DateTime FDate { get; set; }
        public long FItemId { get; set; }
        public float? UnitPrice { get; set; }
        public float? QntP { get; set; }
        public float? QntR { get; set; }
        public float? Discount { get; set; }
        public float? Val { get; set; }
        public int Type { get; set; }
    }
}
