using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement
{
    public class TransOutBomDto
    {
        public int Serial { get; set; }
        public int? BomSerial { get; set; }
        public long? ItemId { get; set; }
        public decimal? FQuantity { get; set; }
        public int? UnitId { get; set; }
        public int? FeatureId { get; set; }
        public float CostValue { get; set; }
    }
}
