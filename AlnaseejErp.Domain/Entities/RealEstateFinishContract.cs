using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class RealEstateFinishContract
    {
        public int FId { get; set; }
        public string PayType { get; set; }
        public decimal FValue { get; set; }
        public DateTime FDate { get; set; }
        public decimal FPaid { get; set; }
        public decimal FRemain { get; set; }
        public DateTime? PaidDate { get; set; }
        public string DocNo { get; set; }
        public int FBuildingId { get; set; }
        public int FUnitId { get; set; }
        public int FBuyerId { get; set; }
    }
}
