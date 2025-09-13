using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
   public class ProductionSettingSearchDto
    {
      
        public int Id { get; set; }
        public int? OperationId { get; set; }
        public int? BranchId { get; set; }
        public int? StoreOut { get; set; }
        public int? StoreIn { get; set; }
        public int? StoreFinish { get; set; }
    }
}
