using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VDstPlan
    {
        public int FId { get; set; }
        public int FYear { get; set; }
        public int Period { get; set; }
        public int SlsCustTypeId { get; set; }
        public int ItemId { get; set; }
        public int UnitId { get; set; }
        public int Quantity { get; set; }
        public float ItemValue { get; set; }
    }
}
