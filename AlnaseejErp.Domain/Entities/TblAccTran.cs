using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblAccTran
    {
        public int FId { get; set; }
        public int FBankId { get; set; }
        public string FAccNo { get; set; }
        public byte FType { get; set; }
        public decimal FValue { get; set; }
        public int FCurId { get; set; }
        public float FRate { get; set; }
        public decimal FLocalValue { get; set; }
        public DateTime FDate { get; set; }
        public string FNote { get; set; }
        public int CustId { get; set; }
        public int SuppId { get; set; }
        public int EmpId { get; set; }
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
        public DateTime MaturityDate { get; set; }
        public long CheckNo { get; set; }
        public string IssueAccountNo { get; set; }
        public string IssueBank { get; set; }
        public bool Budget { get; set; }
        public int CreditCardType { get; set; }
        public float TxtCcExpense { get; set; }
        public string Receiver { get; set; }
        public bool LomarRp { get; set; }
        public int BankAccountFacilityId { get; set; }
        public DateTime DueDate { get; set; }
        public float FValueBankAccountFacility { get; set; }
        public int JournalId { get; set; }
    }
}
