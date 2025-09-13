using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
   public class ProductionWorkerOrderEditDto
    {
        public long Id { get; set; }
        public DateTime? TransactionDate { get; set; }
        public int? OrderId { get; set; }
        public int? WorkerId { get; set; }
        public int? OperationId { get; set; }
        public long? ItemProducedId { get; set; }
        public float? Quantity { get; set; }
        public string Notes { get; set; }

    }
}
