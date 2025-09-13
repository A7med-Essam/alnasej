using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewBdgTermAcc
    {
        public int TermId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public decimal? FDeptLoc { get; set; }
        public decimal? FCrdtLoc { get; set; }
        public int? FMonth { get; set; }
        public int? FYear { get; set; }
        public int FState { get; set; }
        public long AccId { get; set; }
    }
}
