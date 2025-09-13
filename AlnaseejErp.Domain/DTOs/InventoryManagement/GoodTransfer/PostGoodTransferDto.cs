using AlnaseejErp.Domain.DTOs.InventoryManagement.Transfer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.GoodTransfer
{
    public class PostGoodTransferDto
    {
        public int FId { get; set; }
        public int FStoreOut { get; set; }
        public int FSubStoreOut { get; set; }
        public int FromBranch { get; set; }

        public ICollection<GoodTransferDtlDto> TransferDtls { get; set; }
    }
}
