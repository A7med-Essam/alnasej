using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SealseOrederRady
{
    public class PostSalesOrderDto
    {
        [Required]
        public int InvId { get; set; }
        [Required]
        public int CashInvoiceType { get; set; }
    }
}
