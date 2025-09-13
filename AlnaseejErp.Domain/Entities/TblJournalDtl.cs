using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblJournalDtl
    {
        public int RecNum { get; set; }
        public int FId { get; set; }
        public int FJournalId { get; set; }
        public long FAccountId { get; set; }
        public string FSubAcc { get; set; }
        public string FDocId { get; set; }
        public DateTime FDocDate { get; set; }
        public decimal FDeptLoc { get; set; }
        public decimal FCrdtLoc { get; set; }
        public decimal FDeptFrgn { get; set; }
        public decimal FCrdtFrgn { get; set; }
        public int FCurrencyId { get; set; }
        public float FRate { get; set; }
        public long AccountAnalysisId { get; set; }
        public long AccountActivityId { get; set; }
        public long CostCenterId { get; set; }
        public int Cc { get; set; }
        public int Cc2 { get; set; }
        public int Cc3 { get; set; }
        public bool Documented { get; set; }

        public virtual TblAccount FAccount { get; set; }
        public virtual TblJournalHdr FJournal { get; set; }
    }
}
