using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewSale
    {
        public int FInvId { get; set; }
        public DateTime FDate { get; set; }
        public string TypeA { get; set; }
        public string Type { get; set; }
        public int CustId { get; set; }
        public string CustNameA { get; set; }
        public string CustName { get; set; }
        public double? Value { get; set; }
        public double? Discount { get; set; }
        public double? ValueAfterDiscount { get; set; }
        public double? Salestax { get; set; }
        public double? CommercialTax { get; set; }
        public double? Net { get; set; }
        public bool FPosted { get; set; }
        public int FType { get; set; }
        public int FBranchId { get; set; }
        public double? TotalItemTax { get; set; }
    }
}
