using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewJournalCc
    {
        public int JournalHdrId { get; set; }
        public DateTime FEntryDate { get; set; }
        public int JournalDtlId { get; set; }
        public long FAccountId { get; set; }
        public int CostCenterId { get; set; }
        public decimal DebtValueFrn { get; set; }
        public decimal CreditValueFrn { get; set; }
        public int FCurrencyId { get; set; }
        public float FRate { get; set; }
        public float? DebtValueLocal { get; set; }
        public float? CreditValueLocal { get; set; }
        public bool Documented { get; set; }
    }
}
