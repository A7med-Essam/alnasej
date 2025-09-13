using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCcDtl
    {
        public int JournalHdrId { get; set; }
        public int JournalDtlId { get; set; }
        public int CostCenterId { get; set; }
        public float? FValue { get; set; }
        public int CompId { get; set; }
        public int BranchId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public int Parent { get; set; }
    }
}
