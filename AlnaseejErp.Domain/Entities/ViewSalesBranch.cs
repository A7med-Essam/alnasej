using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewSalesBranch
    {
        public long? FGroupId { get; set; }
        public long FItemCode { get; set; }
        public DateTime FDate { get; set; }
        public float Quentity { get; set; }
        public float? Value { get; set; }
        public int FBranchId { get; set; }
        public int FCustomerId { get; set; }
    }
}
