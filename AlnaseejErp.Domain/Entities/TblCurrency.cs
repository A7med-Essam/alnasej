using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblCurrency
    {
        public TblCurrency()
        {
            ArApPaymentHdrs = new HashSet<ArApPaymentHdr>();
            TblBankAccounts = new HashSet<TblBankAccount>();
            TblCashes = new HashSet<TblCash>();
        }

        public int FCurCode { get; set; }
        public string FCurName { get; set; }
        public string FCurNameA { get; set; }
        public decimal? FCurRate { get; set; }
        public bool? FCurStatus { get; set; }
        public bool? FDeleted { get; set; }
        public DateTime? FRepDate { get; set; }
        public int? FBranchId { get; set; }
        public bool? FReplicated { get; set; }
        public string FDigit { get; set; }
        public string FDigitA { get; set; }

        public virtual ICollection<ArApPaymentHdr> ArApPaymentHdrs { get; set; }
        public virtual ICollection<TblBankAccount> TblBankAccounts { get; set; }
        public virtual ICollection<TblCash> TblCashes { get; set; }
    }
}
