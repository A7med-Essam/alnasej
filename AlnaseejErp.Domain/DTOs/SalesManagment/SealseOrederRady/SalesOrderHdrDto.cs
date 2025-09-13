using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SealseOrederRady
{
    public class SalesOrderHdrDto
    {
        public int InvId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerMobile { get; set; }
        public DateTime FDate { get; set; }
        public int CashType { get; set; }
        public string Description { get; set; }
        public string TaxNo { get; set; }
        public bool Posted { get; set; }
        public Bitmap QRCode { get; set; }
        public InvoiceSummaryDto InvoiceSummaryDto { get; set; }
        public  ICollection<SalesOrderDtlDto> SalesOrderDtlDtos { get; set; }
    }
}
