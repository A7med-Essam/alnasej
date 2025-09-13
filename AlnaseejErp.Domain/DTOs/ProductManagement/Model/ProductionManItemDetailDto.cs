using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement.Model
{
    public class ProductionManItemDetailDto
    {
        public int ModelID { get; set; }
        public int FabricID { get; set; }
        public int TatreezeOptionID { get; set; }
        public string FDesc { get; set; }
        public List<ModelTypeDtlDto> ModelTypeDtls { get; set; }
    }

    public class ModelTypeDtlDto
    {
        public int ModelTypeId { get; set; }
        public int ModelTypeDtlId { get; set; }
    }
}
