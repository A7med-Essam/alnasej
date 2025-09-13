using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionSetting
{
    public class ProductionSettingParameterDto
    {
        public int? ID { get; set; }
        public int? OperationID { get; set; }
        public int? BranchID { get; set; }
        public int? StoreOut { get; set; }
        public int? SubStoreOut { get; set; }
        public int? StoreIN { get; set; }
        public int? SubStoreIN { get; set; }
        public int? StoreFinish { get; set; }
        public int? SubStoreFinish { get; set; }
        public bool? Active { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
