using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.InventoryReports
{
    public class SP_ItemsSafetyPointReportDto
    {
        [Key]
        public long ItemID { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public float SafetyPoint { get; set; }
        public Double Quantity { get; set; }
    }
}
