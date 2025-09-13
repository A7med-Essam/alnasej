using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblContract
    {
        public int FContrCode { get; set; }
        public string FContrDesc { get; set; }
        public int? FLocationCode { get; set; }
        public bool? FWithItems { get; set; }
        public byte? FType { get; set; }
        public decimal? FAmount { get; set; }
        public byte? FAmountType { get; set; }
        public int? FSupplier { get; set; }
        public DateTime? FFrom { get; set; }
        public DateTime? FTo { get; set; }
        public bool? FDeleted { get; set; }
        public DateTime? FRepDate { get; set; }
        public int? FBranchId { get; set; }
        public bool? FReplicated { get; set; }
        public decimal? FAmountPaid { get; set; }
    }
}
