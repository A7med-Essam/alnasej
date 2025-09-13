using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.Reports
{
  public  class TotalSalesDto
    {
        public string OriginalValue { get; set; }
        public string TotalDiscount { get; set; }

        public string TaxPercent { get; set; }
        public string NetValue { get; set; }
    }
}
