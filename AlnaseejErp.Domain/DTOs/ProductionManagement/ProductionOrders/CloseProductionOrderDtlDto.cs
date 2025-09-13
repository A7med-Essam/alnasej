using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders
{
    public class CloseProductionOrderDtlDto
    {
        public long ProductionOrderID {get;set;}
        public long SalesOrderID {get;set;}
        public int CustomerID {get;set;}
        public DateTime Date {get;set;}
        public DateTime DeliverDate {get;set; }
        public string Description { get;set;}
        public string CustomerName { get;set;}
        public int ProductionOperationsTypeID { get;set;}
        public float Quantity { get; set; }
        public string BranchName { get; set; }
        public int HoldingId { get; set; }

        public List<float> Quantities { get; set; }
    }
}
