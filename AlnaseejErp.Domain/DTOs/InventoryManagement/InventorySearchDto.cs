using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement
{
    [Serializable]
    public class InventorySearchDto
    {
        public int? FId { get; set; } = null;
        public int? BranchId { get; set; } = null;
        public int? FStoreIn { get; set; } = null;
        public DateTime? FDate { get; set; } =null;
        public string? FDesc { get; set; } = null;
        public bool? FPosted { get; set; } = null;
        public bool? FNotPosted { get; set; } = null;
        [Required]
        public int type { get; set; }



    }
}
