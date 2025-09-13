using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_tblTransOutHDR_SalesManSummaryDto
    {
       [Key]
        public int USERID { get; set; }
        public string USERNAME { get; set; }
        public string FullName { get; set; }
        public int OrderCount { get; set; }
        public decimal OrderValues { get; set; }
        public decimal DiscountValues { get; set; }
        public decimal ThobeQuantity { get; set; }
        public decimal SerwalQuantity { get; set; }
        public decimal SederyQuantity { get; set; }
        public decimal DeglaQuantity { get; set; }





    }
}
