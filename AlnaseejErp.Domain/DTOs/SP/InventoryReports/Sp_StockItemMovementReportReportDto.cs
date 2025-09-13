using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.InventoryReports
{
    public class Sp_StockItemMovementReportReportDto
    {
        [Key]
        public long ItemID { get; set; }
        public long GroupID { get; set; }
        public string GroupNameEn { get; set; }
        public string GroupNameAr { get; set; }
        public string ItemNameEn { get; set; }
        public string ItemNameAr { get; set; }
        public int ItemStatus { get; set; }
        public double OpeningQuantity { get; set; }
        public float OpeningCost { get; set; }
        public double OpeningTotal { get; set; }//
        public double QuantityIn { get; set; }
        public double CostIn { get; set; }
        public double TotalIn { get; set; }
        public double PrevQuantityOut { get; set; }
        public double QuantityOut { get; set; }
        public double CostOut { get; set; }
        public double TotalOut { get; set; }
        public double ReturnedQuantity { get; set; }
        public double ReturnedCost { get; set; }
        public double ReturnedTotal { get; set; }
        public double EndingQuantity { get; set; }
        public float EndingCost { get; set; }
        public double EndingTotal { get; set; }



    }
}
