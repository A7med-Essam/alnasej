using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_SearchSalesOrdersDto
    {
        [Key]
        public long FId { get; set; }
        public DateTime FDate { get; set; }
        public DateTime ValidUntil { get; set; }
        public string FDesc { get; set; }
        public string EmployeeNameA { get; set; }
        public string EmployeeName { get; set; }
        public string CustomerNameA { get; set; }
        public string CustomerName { get; set; }        
    }
}
