using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.Count
{

    public class InventoryHdrUpdatDto
    {
        //[Required(ErrorMessage = "Inv Id is Required")]
        //[Range(1, int.MaxValue, ErrorMessage = "Item Must be Grater Than 0 .")]
        public int InvId { get; set; }

        [Required(ErrorMessage = "Branch Id is Required")]
        [Range(1, int.MaxValue, ErrorMessage = "Item Must be Grater Than 0 .")]
        public int BranchId { get; set; }

        [Required(ErrorMessage = "Stor Id is Required")]
        [Range(1, int.MaxValue, ErrorMessage = "Item Must be Grater Than 0 .")]
        public int StoreId { get; set; }

        [Required(ErrorMessage = "SubStore id is Required")]
        [Range(1, int.MaxValue, ErrorMessage = "Item Must be Grater Than 0 .")]
        public int SubStoreId { get; set; }

        public string Description { get; set; }

        [Required(ErrorMessage = "Unit Id is Required")]
        [Range(0, long.MaxValue, ErrorMessage = "Item Must be Grater Than 0 .")]
        public float StoreValue { get; set; }

        [Required(ErrorMessage = "Actual Value  is Required")]
        [Range(0, long.MaxValue, ErrorMessage = "Item Must be Grater Than 0 .")]
        public float ActualValue { get; set; }

        [Required(ErrorMessage = "Variance Value  is Required")]
        public float VarianceValue { get; set; }

        public DateTime TransDate { get; set; } = DateTime.Now;

        public ICollection<InventoryDtlUpdateDto> InventoryDtlDtos { get; set; }
    }


}
