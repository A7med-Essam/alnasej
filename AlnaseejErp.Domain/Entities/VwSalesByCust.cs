using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwSalesByCust
    {
        public int CustId { get; set; }
        public string CustName { get; set; }
        public string Dist { get; set; }
        public string CustType { get; set; }
        public DateTime FDate { get; set; }
        public double? Qty { get; set; }
        public double? Net { get; set; }
        public double? Averg { get; set; }
    }
}
