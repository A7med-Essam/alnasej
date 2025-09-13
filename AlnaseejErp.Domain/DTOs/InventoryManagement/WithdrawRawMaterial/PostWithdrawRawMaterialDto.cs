using AlnaseejErp.Domain.DTOs.InventoryManagement.Transfer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.WithdrawRawMaterial
{
    public class PostWithdrawRawMaterialDto
    {
        public int FId { get; set; }
        public int FAccountId { get; set; }
        public int FStoreId { get; set; }
        public int FSubStoreId { get; set; }
        public int FromBranch { get; set; }

        public ICollection<GoodTransferDtlDto> TransferDtls { get; set; }
    }
}
