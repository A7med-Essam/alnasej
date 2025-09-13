using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class SalesOrderSearchDto
    {
        public int FBranchID { get; set; }
        public int FUserID { get; set; }
        public int? SalesOrderNo { get; set; }
        public int? ManualSalesOrderNo { get; set; }
        public int? CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustomerMobile { get; set; }
        public DateTime? FDate { get; set; }
    }
}
