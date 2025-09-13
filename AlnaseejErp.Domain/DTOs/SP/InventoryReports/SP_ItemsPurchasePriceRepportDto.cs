using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.InventoryReports
{
    public class SP_ItemsPurchasePriceRepportDto
    {
        [Key]
        public long ItemID { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public DateTime Date { get; set; }
        public float Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public Single TotalValue { get; set; }

    }
}
