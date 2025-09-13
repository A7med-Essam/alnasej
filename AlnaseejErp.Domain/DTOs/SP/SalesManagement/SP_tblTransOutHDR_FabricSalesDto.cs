using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_tblTransOutHDR_FabricSalesDto
    {
        [Key]
        public int FabricID { get; set; }
        public string ItemNameEn { get; set; }
        public string ItemNameAr { get; set; }
        public decimal Quantity { get; set; }
        public decimal QuantityPercent { get; set; }
    }
}
