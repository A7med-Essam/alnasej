using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.ItemMovementCardReport
{
    [Keyless]
    public class Sp_ItemMovementCardReportDto
    {
        public long TransactionID { get; set; }
        public int TypeID { get; set; }
        public string TransactionTypeEn { get; set; }
        public string TransactionTypeAr { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; }
        public long ItemID { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public float Quantity { get; set; }
    }
}
