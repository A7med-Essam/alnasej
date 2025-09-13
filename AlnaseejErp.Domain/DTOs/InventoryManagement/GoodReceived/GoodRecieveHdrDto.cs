using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.GoodReceived
{
   public   class GoodRecieveHdrDto
    {
        public int FId { get; set; }
        public string FromBranchName { get; set; }
        public string ToBranchName{ get; set; }
        public string FromStoreName { get; set; }
        public string ToStoreName { get; set; }
        public string FromSubStoreName { get; set; }
        public string ToSubStoreName { get; set; }
        public DateTime FDate { get; set; }
        public string FDesc { get; set; }
        public bool Posted { get; set; }
        public int DocTransferId { get; set; }
        public int TypeId { get; set; }

        public ICollection<GoodRecieveDtlDto> goodRecieveDtlDtos { get; set; }
        }
    
}
