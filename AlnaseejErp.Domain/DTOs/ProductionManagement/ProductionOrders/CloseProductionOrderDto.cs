using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders
{
    public class CloseProductionOrderDto
    {
  
        public int ProductionOperationsTypeID { get;set;}
        public int ProductionOrderID { get; set; }
        public int SalesOrderID { get; set; }
        public int CustomerID { get; set; }

    }
}
