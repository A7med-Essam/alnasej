using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
   public class ImFeatureDto
    {
        public int FeatureId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public bool IsSystem { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }

    }
}
