using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class SuppliementOrder
    {
        public int CustId { get; set; }
        public DateTime FDate { get; set; }
        public int DocumentCode { get; set; }
        public decimal ValueDebtFrgn { get; set; }
        public double? ValueCrdtFrgn { get; set; }
        public int Currency { get; set; }
        public float? Rate { get; set; }
        public float? ValueDebtLocal { get; set; }
        public double? ValueCrdtLocal { get; set; }
        public string Description { get; set; }
        public int Type { get; set; }
        public int SubType { get; set; }
        public int SalesOrderNo { get; set; }
    }
}
