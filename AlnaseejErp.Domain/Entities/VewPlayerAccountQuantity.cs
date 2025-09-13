using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewPlayerAccountQuantity
    {
        public long ItemId { get; set; }
        public int PlayerId { get; set; }
        public DateTime DocDate { get; set; }
        public float OpeningBalanceQ { get; set; }
        public float? ReturnedWithoutInoviceQ { get; set; }
        public float? InvoicedQ { get; set; }
        public float? IssuedToRootQ { get; set; }
        public float? ReturnedFromRootQ { get; set; }
        public float? Rate { get; set; }
        public string Description { get; set; }
        public int UnitId { get; set; }
        public int UnitSort { get; set; }
        public int LastUnit { get; set; }
        public int DocId { get; set; }
    }
}
