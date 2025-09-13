using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewAccBlncByCc
    {
        public long FAccountId { get; set; }
        public int CostCenterId { get; set; }
        public decimal FCrdtLoc { get; set; }
        public decimal FDeptLoc { get; set; }
        public DateTime FEntryDate { get; set; }
    }
}
