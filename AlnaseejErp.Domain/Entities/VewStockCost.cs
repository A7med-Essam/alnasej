using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewStockCost
    {
        public int StoreStore { get; set; }
        public long StoreItem { get; set; }
        public double StoreQnt { get; set; }
        public int CostStore { get; set; }
        public int CostItem { get; set; }
        public float CostQnt { get; set; }
        public decimal CostRate { get; set; }
    }
}
