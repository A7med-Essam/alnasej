using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SealseOrederRady
{
    public class SalesOrderHdrUpdateDto
    {
        public int InvId { get; set; }

        public int CashInvoiceType { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public int CashType { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public InvoiceSummaryDto InvoiceSummaryDto { get; set; }

        [Required]
        public  ICollection<SalesOrderDtlUpdateDto> salesOrderDtlUpdateDtos { get; set; }
    }
}
