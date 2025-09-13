using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.GoodReceived
{
    public class SearchTransferOrderParamsDto
    {
        public int? TransferHdrId { get; set; }
        public int? FromBranch { get; set; }
        public string Description { get; set; }
        public DateTime? Date { get; set; }
    }
}
