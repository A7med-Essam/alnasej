using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.Reports
{
    public class GroupSummaryReportDto
    {
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string BranchID { get; set; }
        public string UserId { get; set; }
        public bool CustomerDelivery { get; set; }
    }
}
