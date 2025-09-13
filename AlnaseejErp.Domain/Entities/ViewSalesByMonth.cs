using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewSalesByMonth
    {
        public int? FGroupId { get; set; }
        public DateTime FDate { get; set; }
        public float? Value { get; set; }
        public float? ValuePercent { get; set; }
        public int FBranchId { get; set; }
        public int FCustomerId { get; set; }
        public float FQuantity { get; set; }
        public float FQuantityPercent { get; set; }
    }
}
