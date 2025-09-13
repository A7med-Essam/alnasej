using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblBankAccount
    {
        public int FBankId { get; set; }
        public int FCurId { get; set; }
        public string FAccNo { get; set; }
        public decimal FOpenBlnc { get; set; }
        public decimal FCurBlnc { get; set; }
        public string FDesc { get; set; }
        public bool FTransed { get; set; }
        public long UserCode { get; set; }
        public DateTime Xdate { get; set; }
        public bool FOverDraft { get; set; }
        public long FOverDraftAccId { get; set; }
        public double FMaximumLimit { get; set; }
        public bool FExpoted { get; set; }
        public float MaxLc { get; set; }
        public float MaxLg { get; set; }
        public string SwiftCode { get; set; }
        public string Iban { get; set; }
        public bool? Hr { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }

        public virtual TblBank FBank { get; set; }
        public virtual TblCurrency FCur { get; set; }
    }
}
