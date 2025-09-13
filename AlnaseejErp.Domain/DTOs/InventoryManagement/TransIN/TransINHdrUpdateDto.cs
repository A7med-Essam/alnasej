using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement
{
    public class TransINHdrUpdateDto
    {
        public TransINHdrUpdateDto()
        {
            transInDtlUpdateDtos = new List<TransInDtlUpdateDto>();
        }
        public int FId { get; set; }
        public int BranchId { get; set; }
        public int FStoreIn { get; set; }
        public int FSubStoreIn { get; set; }
        public DateTime? FDate { get; set; }
        [Required]
        public string FDesc { get; set; }
        public int FSupId { get; set; }
        [Required]
        public string SupplierReceivingNo { get; set; }
        public int CashId { get; set; }
        [Required]
        public string AccountNo { get; set; }
        [Required]
        [Range(minimum: 0, maximum: 400,ErrorMessage = "from {1} to {2} only Values allowed allowed range.")]
        public int FType { get; set; }
        public int SupplimentOrderId { get; set; }
        public bool chkPriceWithoutVat { get; set; }
        public bool chkPriceWithVat { get; set; }
        public bool chkWithoutVat { get; set; }
        public TransInSummeryDto TransInSummeryDto { get; set; }
        public List<TransInDtlUpdateDto> transInDtlUpdateDtos { get; set; }

    }
    public class TransInSummeryDto
    {

        public float DiscountPercent { get; set; } = 0;
        public decimal DiscountValue { get; set; } = 0;
        public float VatPercent { get; set; } = 0;
        public decimal VatValue { get; set; } = 0;
    }
}
