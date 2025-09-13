using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewWorkOrder
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime FDate { get; set; }
        public float FInvValue { get; set; }
        public double LabourCost { get; set; }
        public double? MaterialCost { get; set; }
    }
}
