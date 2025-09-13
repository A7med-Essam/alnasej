using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCrSalesBranch
    {
        public DateTime FDate { get; set; }
        public long CurBranchId { get; set; }
        public double? OneNetValueCash { get; set; }
        public double? OneNetValueCredit { get; set; }
        public double? TwoNetValueCash { get; set; }
        public double? TwoNetValueCredit { get; set; }
        public double? ThreeNetValueCash { get; set; }
        public double? ThreeNetValueCredit { get; set; }
        public double? FourNetValueCash { get; set; }
        public double? FourNetValueCredit { get; set; }
        public double? FiveNetValueCash { get; set; }
        public double? FiveNetValueCredit { get; set; }
    }
}
