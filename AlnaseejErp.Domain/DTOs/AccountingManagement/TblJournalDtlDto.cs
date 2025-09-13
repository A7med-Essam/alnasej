using System;
using System.Collections.Generic;

namespace AlnaseejErp.Domain.DTOs.AccountingManagement
{
    public class TblJournalDtlDto
    {
        public int FId { get; set; }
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
        public List<TblJournalDtlCostingCenterDto> JournalDtlCostingCenters { get; set; }
    }
}
