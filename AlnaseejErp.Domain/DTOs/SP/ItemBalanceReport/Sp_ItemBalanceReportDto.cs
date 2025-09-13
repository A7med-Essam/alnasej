using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.ItemBalanceReport
{
    public class Sp_ItemBalanceReportDto
    {
        public long ItemID { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public decimal FUnitPrice { get; set; }
        public decimal FUnitPriceM { get; set; }
        public decimal FUnitPriceL { get; set; }
        public int? FBranchID { get; set; }
        public string BranchEnglishName { get; set; }
        public string BranchArabicName { get; set; }
        [Key]
        public int? FStoreID { get; set; }
        public string StoreEnglishName { get; set; }
        public string StoreArabicName { get; set; }
        public int? FSubStoreID { get; set; }
        public string SubStoreEnglishName { get; set; }
        public string SubStoreArabicName { get; set; }
        public double? Quantity { get; set; }
    }
}
