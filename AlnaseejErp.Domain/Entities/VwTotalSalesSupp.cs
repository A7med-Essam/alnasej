using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwTotalSalesSupp
    {
        public int FCustomerId { get; set; }
        public DateTime FDate { get; set; }
        public long FItemCode { get; set; }
        public float? UnitPrice { get; set; }
        public float? QntS { get; set; }
        public float QntR { get; set; }
        public float? Discount { get; set; }
        public float? Val { get; set; }
        public int Type { get; set; }
        public int InvType { get; set; }
    }
}
