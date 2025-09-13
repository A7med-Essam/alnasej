using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders
{
    public class ProductionOrderRawMaterialSearchDto
    {
        public int? ProductionOrderID {get;set;}
        public int? SalesOrderID {get;set;}
        public int? CustomerID {get;set;}
        public DateTime? Date {get;set;}
        public string Description { get;set;}
        public string CustomerName { get;set;}
        public int? ProductionOperationsTypeID { get;set;}
    }
}
