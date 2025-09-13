using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class GlCostCenter
    {
        public int CostCenterId { get; set; }
        public int CompId { get; set; }
        public int BranchId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public int Cclevel { get; set; }
        public int Parent { get; set; }
        public string FDesc { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
