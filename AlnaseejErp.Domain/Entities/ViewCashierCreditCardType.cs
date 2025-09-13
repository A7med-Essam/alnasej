using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewCashierCreditCardType
    {
        public int EmpId { get; set; }
        public DateTime FDate { get; set; }
        public float? CreditCard { get; set; }
        public int CrdtCardType { get; set; }
    }
}
