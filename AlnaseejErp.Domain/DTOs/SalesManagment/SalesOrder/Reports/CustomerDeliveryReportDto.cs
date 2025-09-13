using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.Reports
{
    public class CustomerDeliveryReportDto
    {
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string BranchID { get; set; }
        public string UserID { get; set; }
        public string CustomerName { get; set; }
        public string MobileNo { get; set; }
    }
}
