using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement.Model
{
    public class ProductionManItemDtlComponentDto
    {
        public long ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameA { get; set; }
        public float? FQuantity { get; set; }
        public bool Selected { get; set; }
    }
}
