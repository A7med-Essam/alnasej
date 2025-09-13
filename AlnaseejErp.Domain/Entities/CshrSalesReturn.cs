using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class CshrSalesReturn
    {
        public int FInvId { get; set; }
        public DateTime FDate { get; set; }
        public long FItemCode { get; set; }
        public int FUnitId { get; set; }
        public int FeatureId { get; set; }
        public float Squantity { get; set; }
        public decimal Rquantity { get; set; }
        public float? FQuantity { get; set; }
        public float? FPrice { get; set; }
        public float? Stotal { get; set; }
        public float? Rtotal { get; set; }
        public float? Total { get; set; }
        public float FItemTax { get; set; }
        public float ItemPrice { get; set; }
        public float FDisc { get; set; }
    }
}
