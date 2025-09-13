using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewSalesTax
    {
        public int FInvId { get; set; }
        public string FNameA { get; set; }
        public decimal FTotal { get; set; }
        public float FTaxVal { get; set; }
        public float FDiscVal { get; set; }
        public float FCommerceTax { get; set; }
        public double FInvValue { get; set; }
        public DateTime FDate { get; set; }
    }
}
