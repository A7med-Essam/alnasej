using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class DeliverToCustomerDto
    {
       public int SalesOrderID { get; set; }
        public int CustomerID { get; set; }
        public decimal OriginalValue { get; set; }
        public decimal VATValue { get; set; }
        public decimal Netprice { get; set; }
     

    }
}
