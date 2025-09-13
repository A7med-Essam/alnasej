using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement
{
    public class TransInDtlUpdateDto
    {
        public int Serial { get; set; }
        public int FTransId { get; set; }
        [Required]
        public long FItemId { get; set; }
        [Required]
        [Range(minimum: 1, maximum: Int64.MaxValue, ErrorMessage = "from {1} to {2} only Values allowed allowed range.")]
        public float FQuantity { get; set; }
        [Required]
        public decimal FPrice { get; set; }
        public string FDesc { get; set; }
        public int FUnitId { get; set; }
        public float? Total { get; set; }
        public float FDisc { get; set; }
        public float FDiscValue { get; set; }
       

    }
}
