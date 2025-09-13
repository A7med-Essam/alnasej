using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewAamaalCustAccount
    {
        public int FContId { get; set; }
        public DateTime InstDate { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string FDesc { get; set; }
        public bool Invoiced { get; set; }
        public int InvoiceNumber { get; set; }
        public int TypeId { get; set; }
    }
}
