using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
   public class ProductionSettingDto
    {
        public int Id { get; set; }
        public string OperationName { get; set; }
        public string BranchName { get; set; }
        public string StoreOutName { get; set; }
        public string StoreInName { get; set; }
        public string StoreFinishName { get; set; }
        public bool? Active { get; set; }

    }
}
