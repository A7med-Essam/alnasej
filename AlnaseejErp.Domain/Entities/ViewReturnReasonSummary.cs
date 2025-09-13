using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewReturnReasonSummary
    {
        public int FBranchId { get; set; }
        public int FType { get; set; }
        public int ReturnDocId { get; set; }
        public DateTime? FDate { get; set; }
        public int FCustomerId { get; set; }
        public decimal? ReturnInvoiceValue { get; set; }
        public int Currency { get; set; }
        public float Rate { get; set; }
        public decimal? ReturnInvoiceValueLocal { get; set; }
        public string FDesc { get; set; }
        public int ReasonId { get; set; }
        public double? FLocalValue { get; set; }
        public int FInvId { get; set; }
    }
}
