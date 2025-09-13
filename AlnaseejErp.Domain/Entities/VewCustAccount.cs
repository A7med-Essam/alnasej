using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCustAccount
    {
        public int CustId { get; set; }
        public int MainCustomerId { get; set; }
        public DateTime FDate { get; set; }
        public int DocumentCode { get; set; }
        public int OrderNo { get; set; }
        public double ValueDebtFrgn { get; set; }
        public double? ValueCrdtFrgn { get; set; }
        public int Currency { get; set; }
        public float? Rate { get; set; }
        public double? ValueDebtLocal { get; set; }
        public double? ValueCrdtLocal { get; set; }
        public string Description { get; set; }
        public int Type { get; set; }
        public int SubType { get; set; }
        public int YearSerial { get; set; }
        public int FBranchId { get; set; }
    }
}
