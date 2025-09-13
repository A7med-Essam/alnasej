using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ImFeature
    {
        public ImFeature()
        {
            ImFeature1s = new HashSet<ImFeature1>();
            ImItemUnitFeatures = new HashSet<ImItemUnitFeature>();
            TblInvoiceDtls = new HashSet<TblInvoiceDtl>();
            TblItemsStores = new HashSet<TblItemsStore>();
            TblSalesOrderDtlgls = new HashSet<TblSalesOrderDtlgl>();
            TblTransInDtls = new HashSet<TblTransInDtl>();
            TblTransReturnDtls = new HashSet<TblTransReturnDtl>();
            TblTransferDtls = new HashSet<TblTransferDtl>();
        }

        public int FeatureId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public bool IsSystem { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<ImFeature1> ImFeature1s { get; set; }
        public virtual ICollection<ImItemUnitFeature> ImItemUnitFeatures { get; set; }
        public virtual ICollection<TblInvoiceDtl> TblInvoiceDtls { get; set; }
        public virtual ICollection<TblItemsStore> TblItemsStores { get; set; }
        public virtual ICollection<TblSalesOrderDtlgl> TblSalesOrderDtlgls { get; set; }
        public virtual ICollection<TblTransInDtl> TblTransInDtls { get; set; }
        public virtual ICollection<TblTransReturnDtl> TblTransReturnDtls { get; set; }
        public virtual ICollection<TblTransferDtl> TblTransferDtls { get; set; }
    }
}
