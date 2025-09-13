using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class PurchaseOrderHdr
    {
        public PurchaseOrderHdr()
        {
            PurchaseOrderDtls = new HashSet<PurchaseOrderDtl>();
        }

        public int OrderId { get; set; }
        public int RequestId { get; set; }
        public int SupplierId { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderDescription { get; set; }
        public int StatusId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedUser { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int ModifiedUser { get; set; }
        public DateTime PostedDate { get; set; }
        public int PostedUser { get; set; }
        public bool Posted { get; set; }

        public virtual ICollection<PurchaseOrderDtl> PurchaseOrderDtls { get; set; }
    }
}
