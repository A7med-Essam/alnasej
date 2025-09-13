using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders
{
    public class CustomeMadeBomDto
    {
        public string FabricNameEN { get; set; }
        public string FabricNameAR { get; set; }
        [Key]
        public int Serial { get; set; }
        //  public int? BomSerial { get; set; }
        public long? FabricId { get; set; }
        public decimal? FabricQuantity { get; set; }
        public int? ItemUnitID { get; set; }
        public float? AvailableQuantity { get; set; }
        public float? NewBalanceQuantity { get; set; }
        public long OrderID { get; set; }
        public long SalesOrderID { get; set; }
        public int ModelID { get; set; }
        public string ModelNamEEN { get; set; }
        public string ModelNamEAR { get; set; }
        public float ItemQuantity { get; set; }
        public float? FabricWidth { get; set; }
        public int? FabricUnitID { get; set; }
        public int FabricFeatureID { get; set; }
    }
}
