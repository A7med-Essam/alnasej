using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCashierCashTotal
    {
        public int EmpId { get; set; }
        public DateTime FDate { get; set; }
        public float? Cash { get; set; }
        public float? CreditCard { get; set; }
        public decimal ReturnedValue { get; set; }
        public float? Total { get; set; }
        public decimal CloseCash { get; set; }
        public float CloseCredit { get; set; }
    }
}
