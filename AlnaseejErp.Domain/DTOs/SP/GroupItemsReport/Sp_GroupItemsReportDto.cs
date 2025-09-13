using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.GroupItemsReport
{
    public class Sp_GroupItemsReportDto
    {
        [Key]
        public long ItemID { get; set; }
        public string ItemNameEn { get; set; }
        public string ItemNameAR { get; set; }
        public string Description { get; set; }
        public decimal? FPrice { get; set; }
        public decimal FUnitPriceXXXS { get; set; }
        public decimal FUnitPriceXXS { get; set; }
        public decimal FUnitPriceXS { get; set; }
        public decimal FUnitPrice { get; set; }
        public decimal FUnitPriceM { get; set; }
        public decimal FUnitPriceL { get; set; }
        public decimal FPackagePrice { get; set; }
        public int? FItemtype { get; set; }
        public string ItemTypeEn { get; set; }
        public string ItemTypeAr { get; set; }
        public int? FUnit { get; set; }
        public string UnitEn { get; set; }
        public string UnitAR { get; set; }
        public int? FSupplierID { get; set; }
        public string SupplierEn { get; set; }
        public string SupplierAr { get; set; }
        public string SupplierItemCode { get; set; }
        public string FabricType { get; set; }
        public float? FabricWidth { get; set; }
    }
}
