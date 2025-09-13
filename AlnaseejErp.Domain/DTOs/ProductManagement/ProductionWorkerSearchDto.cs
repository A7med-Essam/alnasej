using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
   public class ProductionWorkerSearchDto
    {
        public int? WorkerId { get; set; }
        public int? WorkerCategoryId { get; set; }
        public int? MachineId { get; set; }
    }
}
