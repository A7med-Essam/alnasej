using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class AccountBalance
    {
        public int Id { get; set; }
        public decimal DebitLocal { get; set; }
        public decimal CreditLocal { get; set; }
        public decimal DebitForgin { get; set; }
        public decimal CreditForgin { get; set; }
        public int CurrencyId { get; set; }
        public long AccountId { get; set; }
        public bool Posted { get; set; }
    }
}
