using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders
{
    public class SearchProductionOrderDto
    {
        public int? SalesOrderID { get; set; }
        public DateTime? Date { get; set; }
        public string Description { get; set; }
    }
}
