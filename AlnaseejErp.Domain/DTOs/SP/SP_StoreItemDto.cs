using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP
{
    public class SP_StoreItemDto
    {
        [Key]
        public long FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public int? Funit { get; set; }
        public decimal FPackagePrice { get; set; }
        public bool? FService { get; set; }
        public bool? Sales { get; set; }
        public double fQuantity { get; set; }
        public int ItemPoints { get; set; }
    }
}