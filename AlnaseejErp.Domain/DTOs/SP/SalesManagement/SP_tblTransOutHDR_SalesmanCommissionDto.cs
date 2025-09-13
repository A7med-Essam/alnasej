using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_tblTransOutHDR_SalesmanCommissionDto
    {    
        [Key]
        public long ItemID { get; set; }
        public string ItemNameEn { get; set; }
        public string ItemNameAr { get; set; }
        public double Quantity { get; set; }
        public float CommissionVal { get; set; }
        public double Value { get; set; }
       
    }
}
