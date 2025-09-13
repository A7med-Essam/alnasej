using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewOcheckWallet
    {
        public int WalletId { get; set; }
        public string CheckId { get; set; }
        public int CurrId { get; set; }
        public decimal FValue { get; set; }
        public long AccountId { get; set; }
        public string BankAccountId { get; set; }
        public string IssueBank { get; set; }
        public float FRate { get; set; }
        public int LastStatus { get; set; }
        public float? FLocalValue { get; set; }
        public int PrePaidId { get; set; }
        public int SupplierId { get; set; }
        public DateTime DueDate { get; set; }
    }
}
