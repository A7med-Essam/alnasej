using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders
{
    public class ReadyMadeBomDto
    {
        public string FabricName { get; set; }
        public int Serial { get; set; }
        public int? BomSerial { get; set; }
        public long? FabricId { get; set; }
        public decimal? FabricQuantity { get; set; }
        public int? UnitId { get; set; }
      public float? AvailableQuantity { get; set; }
      public float? NewBalanceQuantity { get; set; }
        
    }
}
