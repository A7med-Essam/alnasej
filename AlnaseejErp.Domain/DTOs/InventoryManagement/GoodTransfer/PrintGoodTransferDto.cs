using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.GoodTransfer
{
    public class PrintGoodTransferDto
    {
        public int FId { get; set; }
        public string FDate { get; set; }
        public string FromBranchName { get; set; }
        public string StoreOutName { get; set; }
        public string ToBranchName { get; set; }
        public int JournalID { get; set; }
        public string FDesc { get; set; }

        public ICollection<TransferDtlDto> TransferDtlDtos { get; set; }
    }
}
