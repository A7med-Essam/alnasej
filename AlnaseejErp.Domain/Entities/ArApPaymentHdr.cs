using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ArApPaymentHdr
    {
        public ArApPaymentHdr()
        {
            ArApPaymentDtls = new HashSet<ArApPaymentDtl>();
        }

        public int FPayCode { get; set; }
        public DateTime FPayDate { get; set; }
        public int EntityId { get; set; }
        public string FPayDesc { get; set; }
        public string FPerson { get; set; }
        public int FPayType { get; set; }
        public string FNotes { get; set; }
        public decimal FPayValue { get; set; }
        public bool FDeleted { get; set; }
        public DateTime FRepDate { get; set; }
        public int FBranchId { get; set; }
        public bool FReplicated { get; set; }
        public bool FPosted { get; set; }
        public string FReceiptNo { get; set; }
        public int PrePaidId { get; set; }
        public int BankId { get; set; }
        public string AccountId { get; set; }
        public string CheckNo { get; set; }
        public DateTime CheckDate { get; set; }
        public int CashId { get; set; }
        public int FCurId { get; set; }
        public decimal LocalVal { get; set; }
        public short SuppCust { get; set; }
        public bool LomarRp { get; set; }
        public int CurBranchId { get; set; }

        public virtual TblCurrency FCur { get; set; }
        public virtual TblPayType FPayTypeNavigation { get; set; }
        public virtual ICollection<ArApPaymentDtl> ArApPaymentDtls { get; set; }
    }
}
