using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.GoodReceived
{
   public  class GoodRecieveHdrUpdateDto
    {

        public int FId { get; set; }
        public DateTime FDate { get; set; }
        [Required]
        public string FDesc { get; set; }
        [Required]
        public int DocTransferId { get; set; }

        public ICollection<GoodRecieveDtlUpdateDto> goodRecieveDtlUpdateDtos { get; set; }
        }
    
}
