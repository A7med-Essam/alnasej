using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewTotalPurchase
    {
        public int FSupId { get; set; }
        public DateTime FDate { get; set; }
        public long FItemId { get; set; }
        public int FUnitId { get; set; }
        public float? UnitPrice { get; set; }
        public float? QuantityIn { get; set; }
        public float? QuantityOut { get; set; }
        public float? QuantityNet { get; set; }
        public float? LineValue { get; set; }
        public int StoreId { get; set; }
        public int FBranchId { get; set; }
        public int FId { get; set; }
        public bool LastUnit { get; set; }
        public bool FPosted { get; set; }
        public float FRates { get; set; }
        public float FRate { get; set; }
    }
}
