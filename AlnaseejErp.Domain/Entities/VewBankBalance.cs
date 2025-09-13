using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewBankBalance
    {
        public string BankAccountId { get; set; }
        public int CurrId { get; set; }
        public decimal CurrenBalance { get; set; }
        public float? SumOfoutChechs { get; set; }
        public DateTime DuDate { get; set; }
        public double? ImportChecks { get; set; }
        public int FBankId { get; set; }
    }
}
