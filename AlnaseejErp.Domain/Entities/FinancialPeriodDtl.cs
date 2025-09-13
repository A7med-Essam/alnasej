using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class FinancialPeriodDtl
    {
        public int Id { get; set; }
        public int PeriodId { get; set; }
        public DateTime MonthFrom { get; set; }
        public DateTime MonthTo { get; set; }
        public bool PartialLock { get; set; }
        public bool CompleteLock { get; set; }
    }
}
