using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCashAccBalance
    {
        public int TransId { get; set; }
        public int FBranchId { get; set; }
        public int BankId { get; set; }
        public int FCashId { get; set; }
        public string AccNo { get; set; }
        public decimal FValue { get; set; }
        public int FCurId { get; set; }
        public float FRate { get; set; }
        public decimal FLocalValue { get; set; }
        public DateTime FDate { get; set; }
        public string FNote { get; set; }
        public byte InOut { get; set; }
        public bool Posted { get; set; }
        public int CustId { get; set; }
        public int SuppId { get; set; }
        public int CashOrChek { get; set; }
    }
}
