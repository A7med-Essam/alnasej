using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewLc
    {
        public long CreditId { get; set; }
        public string CreditNumber { get; set; }
        public DateTime? CreditDate { get; set; }
        public int? CreditBankId { get; set; }
        public int? CreditSupplierId { get; set; }
        public int? CustomerId { get; set; }
        public float? CreditAmount { get; set; }
        public float Used { get; set; }
        public float? Remain { get; set; }
        public float RefinanceValue { get; set; }
        public float CommissionValue { get; set; }
        public float CashMarginValue { get; set; }
        public int? CreditType { get; set; }
        public int? CreditDuran { get; set; }
        public int? CreditMethod { get; set; }
        public int? CreditStatus { get; set; }
        public int KindId { get; set; }
    }
}
