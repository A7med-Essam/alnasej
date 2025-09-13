using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCashTransDtl
    {
        public int FId { get; set; }
        public int BranchId { get; set; }
        public int CashId { get; set; }
        public DateTime FDate { get; set; }
        public int CurrencyId { get; set; }
        public float Rate { get; set; }
        public decimal DebtValue { get; set; }
        public decimal DebtLocalValue { get; set; }
        public decimal CreditValue { get; set; }
        public decimal CreditLocalValue { get; set; }
        public string Notes { get; set; }
        public byte TypeId { get; set; }
        public string FBillNo { get; set; }
        public bool Gl { get; set; }
        public long Acc1 { get; set; }
        public long Acc2 { get; set; }
        public int GlType { get; set; }
        public bool Posted { get; set; }
        public int Serial { get; set; }
        public bool Cc { get; set; }
        public int CostCenterId { get; set; }
        public int CostCenterId2 { get; set; }
        public int CustId { get; set; }
        public int SuppId { get; set; }
        public bool Budget { get; set; }
        public string Receiver { get; set; }
        public DateTime AuditDate { get; set; }
        public bool LomarRp { get; set; }
        public int SubType { get; set; }
        public int? JournalId { get; set; }
    }
}
