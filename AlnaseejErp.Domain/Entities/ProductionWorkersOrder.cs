using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ProductionWorkersOrder
    {
        public long Id { get; set; }
        public DateTime? TransactionDate { get; set; } = DateTime.Now;
        public int? OrderId { get; set; }
        public int? WorkerId { get; set; }
        public int? OperationId { get; set; }
        public long? ItemProducedId { get; set; }
        public float? Quantity { get; set; }
        public string Notes { get; set; }
    }
}
