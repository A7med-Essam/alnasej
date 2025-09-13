using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
   public class ProductionOrderWorkerDto
    {
        public long ID { get; set; }
        public int WorkerID { get; set; }
        public DateTime? TransactionDate { get; set; }
        public int? OperationId { get; set; }
        public long? ItemProducedId { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string ModelNameEn { get; set; }
        public string ModelNameAr { get; set; }
        public float Quantity { get; set; }
        public string Notes { get; set; }
      
    }
}
