using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders
{
    public class ProductionOrderDto
    {
        public DateTime FDate { get; set; }
        public string Description { get; set; }
        public List<ProductionOrderDtlDto> ProductionOrderDtls { get; set; }
    }
}
