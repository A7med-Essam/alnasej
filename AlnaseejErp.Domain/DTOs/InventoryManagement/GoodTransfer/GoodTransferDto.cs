using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.Transfer
{
    public class GoodTransferDto
    {
        public int FId { get; set; }

        [Required]
        public int FromBranch { get; set; }

        [Required]
        public int ToBranch { get; set; }   

        [Required]
        public int FStoreOut { get; set; }

        [Required]
        public int FSubStoreOut { get; set; }

        [Required]
        public DateTime FDate { get; set; }

        [Required]
        public string FDesc { get; set; }

        public int FUserId { get; set; }

        public ICollection<GoodTransferDtlDto> TransferDtls { get; set; }
    }
}
