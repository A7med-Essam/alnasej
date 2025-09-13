using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class UniformProductionWorkersOrderDtl
    {
        public int FId { get; set; }
        public int TransId { get; set; }
        public int WorkerId { get; set; }
        public int ItemProducedId { get; set; }
        public int AssignedQuantity { get; set; }
        public int ProducedQuantity { get; set; }
        public string Description { get; set; }
    }
}
