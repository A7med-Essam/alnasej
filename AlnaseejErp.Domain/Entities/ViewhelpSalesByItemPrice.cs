using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewhelpSalesByItemPrice
    {
        public long FItemCode { get; set; }
        public int? Count { get; set; }
        public decimal FPrice { get; set; }
    }
}
