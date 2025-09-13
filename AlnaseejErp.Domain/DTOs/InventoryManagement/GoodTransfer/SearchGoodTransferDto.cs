using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.GoodTransfer
{
    public class SearchGoodTransferDto
    {
        public int? TransferHdrID { get; set; }
        public int? ToBranchID { get; set; }
        public string Description { get; set; }
        public DateTime? Date { get; set; }
    }
}
