using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class CustomerPointsSetting
    {
        public int Id { get; set; }
        public int PointValue { get; set; }
        public int PointDiscount { get; set; }
        public int DiscountDate { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
