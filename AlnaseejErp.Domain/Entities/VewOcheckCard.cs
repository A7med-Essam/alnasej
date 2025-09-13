using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewOcheckCard
    {
        public int TransId { get; set; }
        public DateTime FDate { get; set; }
        public int WalletId { get; set; }
        public string CheckId { get; set; }
        public string BankAccountId { get; set; }
        public int CurrId { get; set; }
        public decimal FValue { get; set; }
        public long AccountId { get; set; }
        public string Description { get; set; }
        public bool Posted { get; set; }
        public int TransType { get; set; }
        public int AddLess { get; set; }
        public string IssueBank { get; set; }
        public float FRate { get; set; }
        public int LastStatus { get; set; }
        public float? FLocalValue { get; set; }
        public int PrePaidId { get; set; }
        public int SupplierId { get; set; }
        public DateTime DueDate { get; set; }
    }
}
