using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class GrafisModelDetail
    {
        public int Id { get; set; }
        public int GrafisModelHeaderId { get; set; }
        public int MeasurementId { get; set; }
        public decimal Value { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
