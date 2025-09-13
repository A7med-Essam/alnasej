using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCrReturn
    {
        public DateTime FDate { get; set; }
        public int CurBranchId { get; set; }
        public double? NetValueCash { get; set; }
        public double? NetValueCredit { get; set; }
        public double? DiscValCash { get; set; }
        public double? DiscValCredit { get; set; }
    }
}
