using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VDstPlanSl
    {
        public int FId { get; set; }
        public int FYear { get; set; }
        public int Period { get; set; }
        public int EmpId { get; set; }
        public int SupervisorId { get; set; }
        public int ItemId { get; set; }
        public int UnitId { get; set; }
        public float Quantity { get; set; }
        public float ItemValue { get; set; }
    }
}
