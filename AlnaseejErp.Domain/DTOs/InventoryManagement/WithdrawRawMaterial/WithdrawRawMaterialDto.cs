using AlnaseejErp.Domain.DTOs.InventoryManagement.Transfer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.WithdrawRawMaterial
{
    public class WithdrawRawMaterialDto
    {
        public int FId { get; set; }

        [Required(ErrorMessage = "FromBranch is required.")]
        public int FromBranch { get; set; }

        [Required(ErrorMessage = "FStoreOut is required.")]
        public int FStoreOut { get; set; }

        [Required(ErrorMessage = "FSubStoreOut is required.")]
        public int FSubStoreOut { get; set; }

        [Required(ErrorMessage = "PaymentAccountId is required.")]
        public long PaymentAccountId { get; set; }

        [Required(ErrorMessage = "ReasonId is required.")]
        public int ReasonId { get; set; }

        [Required(ErrorMessage = "FDesc is required.")]
        public string FDesc { get; set; }

        public ICollection<GoodTransferDtlDto> TransferDtls { get; set; }
    }
}
