using System;
using System.ComponentModel.DataAnnotations;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.Count
{
    public class InventoryDtlUpdateDto
    {
        
        public int InvId { get; set; }

        [Required(ErrorMessage = "Item Id is Required")]
        [Range(1, long.MaxValue, ErrorMessage = "Item Must be Grater Than 0 .")]
        public long ItemId { get; set; }


        [Required(ErrorMessage = "Unit Id is Required")]
        public int UnitId { get; set; }


        [Required(ErrorMessage = "StoreQuantity Id is Required")]
        public float StoreQuantity { get; set; }


        [Required(ErrorMessage = "ActualQuantity Id is Required")]
        public float ActualQuantity { get; set; }


        [Required(ErrorMessage = "DifferenceQuantity Id is Required")]
        public float DifferenceQuantity { get; set; }


        [Required(ErrorMessage = "Cost Id is Required")]
        public float Cost { get; set; }


        public string FName { get; set; }

        public string FNameA { get; set; }
    }


}
