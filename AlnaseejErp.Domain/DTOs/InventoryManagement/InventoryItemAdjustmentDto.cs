using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement
{
   public class InventoryItemAdjustmentDto
    {
        [Required(ErrorMessage = "StoreItemId is Required")]
        public long StoreItemId { get; set; }
        public float? CurrQuantitiy { get; set; }
    }
}
