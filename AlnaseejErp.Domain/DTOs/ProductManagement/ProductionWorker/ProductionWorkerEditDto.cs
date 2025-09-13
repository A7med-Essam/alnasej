using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
   public class ProductionWorkerEditDto
    {
        public int WorkerId { get; set; }
        public string Description { get; set; }
        public int ProductionOperationId { get; set; }

        public bool Bind { get; set; }

    }
}
