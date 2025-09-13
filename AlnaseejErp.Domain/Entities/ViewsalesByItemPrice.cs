using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewsalesByItemPrice
    {
        public long FItemCode { get; set; }
        public decimal FPrice { get; set; }
        public int? PriceCount { get; set; }
    }
}
