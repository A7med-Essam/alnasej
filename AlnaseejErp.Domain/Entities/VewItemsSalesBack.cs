using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewItemsSalesBack
    {
        public long ItemCode { get; set; }
        public string ItemName { get; set; }
        public string UniteName { get; set; }
        public double? SalesQuant { get; set; }
        public double? QuantityBack { get; set; }
        public double? Net { get; set; }
        public int? InvSalesCount { get; set; }
        public decimal? AvgSalesPrice { get; set; }
        public int? InvBackCount { get; set; }
        public decimal? AvgBackPrice { get; set; }
        public double? Totalback { get; set; }
        public double? TotalNet { get; set; }
        public long GroupId { get; set; }
        public int FId { get; set; }
        public bool LastUnit { get; set; }
        public DateTime FDate { get; set; }
    }
}
