using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders
{
    public class ProductionOrderDtlDto
    {
        public long FItemId { get; set; }
        public int ModelId { get; set; }
        public int FUnitId { get; set; }
        public int FeatureId { get; set; }
        public float FPrice { get; set; }
        public float FQuantity { get; set; }
        public string ItemDesc { get; set; }
    }
}
