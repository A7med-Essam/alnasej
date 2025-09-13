using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SealseOrederRady
{
    public class SalesOrderDtlUpdateDto
    {
        //KEY
        public int InvoiceOrder { get; set; }
        [Required]
        public decimal FPrice { get; set; }
        [Required]
        public long FItemCode { get; set; }
        //[Required]
        //public int FUnitId { get; set; }
        [Required]
        public int InvId { get; set; }
      
        [Required]
        public float SoldQuantity { get; set; }
    }
}
