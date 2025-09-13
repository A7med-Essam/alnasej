using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.GoodReceived
{
    public class PostGoodRecieveDto
    {
        public int FId { get; set; }
        public int FUserId { get; set; }
        public int FStoreId { get; set; }
        public int FSubStoreId { get; set; }
        public int FromBranch { get; set; }
        public ICollection<GoodRecieveDtlUpdateDto> TransferDtls { get; set; }
    }
}
