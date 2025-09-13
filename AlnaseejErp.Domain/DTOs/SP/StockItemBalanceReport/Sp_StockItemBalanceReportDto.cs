using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.StockItemBalanceReport
{
    public class Sp_StockItemBalanceReportDto
    {
        [Key]
        public long ItemID { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public decimal? FPrice { get; set; }
        public decimal FUnitPriceXXXS { get; set; }
        public decimal FUnitPriceXXS { get; set; }
        public decimal FUnitPriceXS { get; set; }
        public decimal FUnitPrice { get; set; }
        public decimal FUnitPriceM { get; set; }
        public decimal FUnitPriceL { get; set; }
        public double Quantity { get; set; }
    }
}
