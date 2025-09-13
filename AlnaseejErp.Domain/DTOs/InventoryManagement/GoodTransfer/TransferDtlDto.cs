using AlnaseejErp.Domain.DTOs.ProductManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.GoodTransfer
{
    public class TransferDtlDto
    {
        public int FTransId { get; set; }
        public long FItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameA { get; set; }
        public int FUnitId { get; set; }
        public DateTime FExpDate { get; set; }
        public float FQuantity { get; set; }
        public float FDisc { get; set; }
        public int InvoiceOrder { get; set; }
        public float FPrice { get; set; }
    }
}
