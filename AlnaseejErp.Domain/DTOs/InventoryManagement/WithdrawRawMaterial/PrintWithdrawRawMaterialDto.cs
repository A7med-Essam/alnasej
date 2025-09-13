using AlnaseejErp.Domain.DTOs.InventoryManagement.GoodTransfer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.WithdrawRawMaterial
{
    public class PrintWithdrawRawMaterialDto
    {
        public int FId { get; set; }
        public string FDate { get; set; }
        public string BranchName { get; set; }
        public string StoreOutName { get; set; }
        public int JournalID { get; set; }
        public string FDesc { get; set; }
        public long PaymentAccountId { get; set; }
        public string AccountName { get; set; }
        public string WithdrawTypeName { get; set; }

        public ICollection<TransferDtlDto> TransferDtlDtos { get; set; }
    }
}
