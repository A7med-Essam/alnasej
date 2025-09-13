using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewSuppAccountLcc
    {
        public int? SuppId { get; set; }
        public int MainSupplierId { get; set; }
        public DateTime? FDate { get; set; }
        public int DocumentCode { get; set; }
        public double? ValueDebtFrgn { get; set; }
        public decimal? ValueCrdtFrgn { get; set; }
        public int Currency { get; set; }
        public decimal Rate { get; set; }
        public double? ValueDebtLocal { get; set; }
        public decimal? ValueCrdtLocal { get; set; }
        public string Description { get; set; }
        public int Type { get; set; }
        public int SubType { get; set; }
        public int? FBranchId { get; set; }
        public int TransInId { get; set; }
    }
}
