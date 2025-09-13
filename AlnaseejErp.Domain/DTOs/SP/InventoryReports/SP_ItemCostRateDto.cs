using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.InventoryReports
{
  public  class SP_ItemCostRateReportDto
    {
        [Key]
        public long ItemID { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public DateTime Date { get; set; }
        public float Quantity { get; set; }
        public float CostRate { get; set; }
        public bool Active { get; set; }
    }
}
