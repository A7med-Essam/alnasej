using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ArApAccHelp
    {
        public int EntityId { get; set; }
        public DateTime FDate { get; set; }
        public int DocumentCode { get; set; }
        public decimal ValueDebtFrgn { get; set; }
        public double ValueCrdtFrgn { get; set; }
        public int Currency { get; set; }
        public decimal Rate { get; set; }
        public decimal? ValueDebtLocal { get; set; }
        public double? ValueCrdtLocal { get; set; }
        public string Description { get; set; }
        public int Type { get; set; }
        public int SubType { get; set; }
        public short SuppCust { get; set; }
        public int FBranchId { get; set; }
        public int MainEntityId { get; set; }
    }
}
