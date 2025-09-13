using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.GoodReceived
{
    public class SearchTransferOrderDto
    {
        public int FId { get; set; }
        public int FromBranch { get; set; }
        public string FDesc { get; set; }
        public DateTime FDate { get; set; }
        public bool FPosted { get; set; }
    }
}
