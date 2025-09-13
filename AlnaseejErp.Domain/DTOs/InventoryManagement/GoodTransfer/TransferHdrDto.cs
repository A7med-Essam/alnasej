using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.GoodTransfer
{
    public class TransferHdrDto
    {
        [Key]
        public int FId { get; set; }
        public int FStoreIn { get; set; }
        public int FSubStoreIn { get; set; }
        public int FStoreOut { get; set; }
        public int FSubStoreOut { get; set; }
        public DateTime FDate { get; set; }
        public string FDesc { get; set; }
        public bool FPosted { get; set; }
        public int FUserId { get; set; }
        public DateTime TransDate { get; set; }
        public int FromBranch { get; set; }
        public int ToBranch { get; set; }
        public long PaymentAccountId { get; set; }
        public int ReasonId { get; set; }

        public ICollection<TransferDtlDto> TransferDtlDtos { get; set; }
    }
}