using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SealseOrederRady
{
    public class ReturndSalesOrderHdrDto
    {
        public int InvId { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public List<ReturndSalesOrderDtlDto> returndSalesOrderDtlDtos { get; set; }
    }
    public class ReturndSalesOrderDtlDto
    {
        public int InvoiceOrder { get; set; }
        public long ItemCode { get; set; }
        public decimal price { get; set; }
        public float Quantity { get; set; }
        public float ReturnedQuantity { get; set; }
        public float RetuningQuantity { get; set; }

    }
}
