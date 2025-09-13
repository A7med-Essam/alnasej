using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.WithdrawRawMaterial
{
    public class SearchWithdrawRawMaterialsDto
    {
        public int? TransferHdrID { get; set; }
        public int? FromBranchID { get; set; }
        public int? StoreOutID { get; set; }
        public long? PaymentAccountID { get; set; }
        public int? WithdrawTypeID { get; set; }
        public DateTime? Date { get; set; }
        public string Description { get; set; }
        public bool IsPosted { get; set; }
        public bool IsNotPosted { get; set; }
    }
}
