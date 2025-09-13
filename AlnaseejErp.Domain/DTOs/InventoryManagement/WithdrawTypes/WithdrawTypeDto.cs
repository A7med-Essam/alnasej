using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.WithdrawTypes
{
    public class WithdrawTypeDto
    {
        [Key]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "English name is required.")]
        public string EnglishName { get; set; }

        [Required(ErrorMessage = "Arabic name is required.")]
        public string ArabicName { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }

        public bool Active { get; set; }

        public bool IsDeleted { get; set; }
    }
}
