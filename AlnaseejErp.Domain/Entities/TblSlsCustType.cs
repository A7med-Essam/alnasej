using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblSlsCustType
    {
        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public bool FUsed { get; set; }
        public string FDesc { get; set; }
        public int FPriceType { get; set; }
        public long AccSalesCost { get; set; }
        public long AccSales { get; set; }
        public long AccSalesReturn { get; set; }
        public long AccDiscount { get; set; }
        public long AccEarnedDiscount { get; set; }
        public int AccCostCenterId { get; set; }
    }
}
