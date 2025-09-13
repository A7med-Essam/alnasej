using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class CustomerCompanyPo
    {
        public int Id { get; set; }
        public int CustomerCompanyId { get; set; }
        public long PurchaseOrderNo { get; set; }
        public int PantQuantity { get; set; }
        public int ShirtQuantity { get; set; }
        public int JacketQuantity { get; set; }
        public int CoverallQuantity { get; set; }
        public int VestQuantity { get; set; }
        public int Year { get; set; }
        public string Buyer { get; set; }
        public DateTime DateIn { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
