using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
   public class ProductionOperationWorkerCreateDto
    {
        public int Id { get; set; }
        public int ProductionOperationId { get; set; }
        public int WorkerId { get; set; }
        public string Description { get; set; }
        public bool Bind { get; set; }

    }
}
