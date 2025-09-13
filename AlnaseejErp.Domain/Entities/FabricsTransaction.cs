using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class FabricsTransaction
    {
        public int Id { get; set; }
        public int SellerId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string MobileNo { get; set; }
        public int Quantity { get; set; }
        public DateTime TransDate { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
