using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_tblTransOutHDR_BranchFabricConsumptionDto
    {
        [Key]
        public int ItemID { get; set; }
        public string ItemNameEn { get; set; }
        public string ItemNameAr { get; set; }
        public decimal Quantity { get; set; }
        public decimal Cost { get; set; }
        public decimal Total { get; set; }
    }
}
