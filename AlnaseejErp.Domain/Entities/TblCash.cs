using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblCash
    {
        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public int FBranchId { get; set; }
        public float FOpenBlnc { get; set; }
        public float FCurBlnc { get; set; }
        public string FDesc { get; set; }
        public bool FTransed { get; set; }
        public int FCurId { get; set; }
        public bool FDeleted { get; set; }
        public int FCompCode { get; set; }
        public string UserCode { get; set; }
        public DateTime Xdate { get; set; }
        public bool FOverDraft { get; set; }
        public decimal FMaximumLimit { get; set; }

        public virtual TblBranch FBranch { get; set; }
        public virtual TblCurrency FCur { get; set; }
    }
}
