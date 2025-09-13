using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.TransIN
{
    public class PrintStockOpeningBalanceDto
    {
        public int FId { get; set; }
        public DateTime? FDate { get; set; }
        public string BranchName { get; set; }
        public string StoreName { get; set; }
        public string FDesc { get; set; }

        public List<TransactionINDtlDto> TransactionInDtlDtos { get; set; }
    }

    public class TransactionINDtlDto
    {
        public long FItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameA { get; set; }
        public float FQuantity { get; set; }
        public decimal FPrice { get; set; }
        public float? Total { get; set; }
    }
}
