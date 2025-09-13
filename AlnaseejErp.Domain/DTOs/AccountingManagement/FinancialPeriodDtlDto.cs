using System;

namespace AlnaseejErp.Domain.DTOs.AccountingManagement
{
    public class FinancialPeriodDtlDto
    {
        public int PeriodId { get; set; }
        public DateTime MonthFrom { get; set; }
        public DateTime MonthTo { get; set; }
        public bool PartialLock { get; set; }
        public bool CompleteLock { get; set; }
    }
}
