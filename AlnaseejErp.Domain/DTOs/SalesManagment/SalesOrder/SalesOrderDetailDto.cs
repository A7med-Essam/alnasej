using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class SalesOrderDetailDto
    {
        public long FID { get; set; }
        public int FTransId { get; set; }
        public long FItemID { get; set; }
        public int FUnitID { get; set; }
        public int FeatureID { get; set; }
        public int ModelID { get; set; }
        public float FQuantity { get; set; }
        public float FPrice { get; set; }
        public string ModelDesc { get; set; }
        public string ItemDesc { get; set; }
        public string ItemDescAr { get; set; }
        public long FabricID { get; set; }
        public string Notes { get; set; }
        public int? FTatreezOptionId { get; set; }
        public bool? IsOuterFabric { get; set; }
        public float CostValue { get; set; }
        public string FabricName { get; set; }
        public int? FFabricWidthId { get; set; }

        public IEnumerable<SalesOrderDetailModelTypeDtlDto> salesOrderDetailModelTypeDtls { get; set; }
        public IEnumerable<SalesOrderMeasurementDto> salesOrderMeasurements { get; set; }
    }
}
