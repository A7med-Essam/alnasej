using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewInvReturn
    {
        public int InvCodeR { get; set; }
        public DateTime InvDateR { get; set; }
        public int InvCodeS { get; set; }
        public DateTime InvDates { get; set; }
        public int FCustomerId { get; set; }
        public long ItemCode { get; set; }
        public float QuantityS { get; set; }
        public decimal FPrice { get; set; }
        public float? ItemDisc { get; set; }
        public float FItemTax { get; set; }
        public float QuantityR { get; set; }
        public decimal FTotal { get; set; }
        public float FTax { get; set; }
        public float FDiscount { get; set; }
        public double FInvValue { get; set; }
        public bool FPosted { get; set; }
        public int FType { get; set; }
    }
}
