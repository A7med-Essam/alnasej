using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewProdIssuedCost
    {
        public int SalesOrderNo { get; set; }
        public string ProdOrderUserId { get; set; }
        public DateTime FDate { get; set; }
        public long FItemId { get; set; }
        public int FUnitId { get; set; }
        public int FeatureId { get; set; }
        public float Q { get; set; }
        public float? TotalCost { get; set; }
        public float AddQ { get; set; }
        public float? AddTotalCost { get; set; }
        public float Qstandard { get; set; }
        public float CostRate { get; set; }
    }
}
