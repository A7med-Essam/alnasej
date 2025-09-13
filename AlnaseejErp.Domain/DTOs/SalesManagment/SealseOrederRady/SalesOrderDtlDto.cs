using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SealseOrederRady
{
    public class SalesOrderDtlDto
    {
        public int InvoiceOrder { get; set; }
        public int FInvId { get; set; }
        public long ItemCode { get; set; }
        public string ItemName { get; set; }
        public string ItemNameAr { get; set; }
        public float Quantity { get; set; }
        public float ReturnedQuantity { get; set; }
        public decimal FPrice { get; set; }
        public float? TotalItemPrice { get; set; }
    }
}