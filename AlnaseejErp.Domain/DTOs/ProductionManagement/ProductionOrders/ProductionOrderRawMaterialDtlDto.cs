using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders
{
    public class ProductionOrderRawMaterialDtlDto
    {
        public long ProductionOrderID {get;set;}
        public long SalesOrderID {get;set;}
        public string CustomerID {get;set;}
        public DateTime Date {get;set;}
        public string Description { get;set;}
        public string CustomerName { get;set;}
        public int ProductionOperationsTypeID { get;set;}
    }
}
