using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCc
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string BranchNameA { get; set; }
        public long AccId { get; set; }
        public string AccName { get; set; }
        public string AccNameA { get; set; }
        public decimal FDeptLoc { get; set; }
        public decimal FCrdtLoc { get; set; }
        public decimal FDeptFrgn { get; set; }
        public decimal FCrdtFrgn { get; set; }
        public DateTime FEntryDate { get; set; }
        public bool FOk { get; set; }
        public bool? FLink { get; set; }
        public int JournalHdrId { get; set; }
        public int JournalDtlId { get; set; }
        public int CcId { get; set; }
        public string CcNameA { get; set; }
        public string CcName { get; set; }
        public int? FAccType { get; set; }
        public string FDocId { get; set; }
        public decimal FValue { get; set; }
        public bool Documented { get; set; }
    }
}
