using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewDiscountByBranch
    {
        public DateTime FDate { get; set; }
        public int FBranchId { get; set; }
        public decimal? ItemDiscVal { get; set; }
        public double? ItemdiscPerc { get; set; }
        public double? InvoiceDiscount { get; set; }
    }
}
