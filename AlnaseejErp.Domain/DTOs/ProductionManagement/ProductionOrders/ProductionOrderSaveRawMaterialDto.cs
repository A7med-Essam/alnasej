using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders
{
    public class ProductionOrderSaveRawMaterialDto
    {
        public int ProductionOrderID {get;set;}
        public int SalesOrderID {get;set;}
       // public int ID {get;set;}
        public int ProductionOperationsTypeID { get; set; }

        public List<ProductionOrderSaveRawMaterialDtlDto> List { get;set;}
        
    }
    public class ProductionOrderSaveRawMaterialDtlDto
    {
       public double FabricQuantity { get; set; }
        public int FabricID { get; set; }
        public double ItemQuantity { get; set; }
        public int FabricUnitID { get; set; }

    }
}
