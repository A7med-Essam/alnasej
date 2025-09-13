using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class GlAccount
    {
        public decimal FId { get; set; }
        public long FAccId { get; set; }
        public string FAccName { get; set; }
        public int FTransId { get; set; }
        public DateTime FTransDate { get; set; }
        public decimal FDebit { get; set; }
        public decimal FCredit { get; set; }
        public decimal FValue { get; set; }
        public int FType { get; set; }
        public string FNotes { get; set; }
        public short FrstLast { get; set; }
        public int? FSubBalance { get; set; }
        public string FEntryId { get; set; }
        public int? FSubBalanceUnpost { get; set; }
    }
}
