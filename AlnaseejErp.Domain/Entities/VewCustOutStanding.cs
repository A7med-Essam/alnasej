using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCustOutStanding
    {
        public int FCustomerId { get; set; }
        public DateTime FDate { get; set; }
        public int TransType { get; set; }
        public float? Debit { get; set; }
        public float? Credit { get; set; }
        public string Notes { get; set; }
    }
}
