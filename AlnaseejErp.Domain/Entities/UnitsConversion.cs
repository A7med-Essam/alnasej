using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class UnitsConversion
    {
        public int Id { get; set; }
        public int MeasurementUnitFrom { get; set; }
        public int MeasurementUnitTo { get; set; }
        public decimal ConversionRate { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
