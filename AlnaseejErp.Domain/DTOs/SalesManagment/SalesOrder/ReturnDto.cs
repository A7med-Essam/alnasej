using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class ReturnDto
    {
        public DateTime Date { get; set; }
        public int CustomerID { get; set; }
        public string Description { get; set; }
        public int SalesOrderID{ get; set; }
        public List<ReturnDtlDto> Details { get; set; }

    }
}
