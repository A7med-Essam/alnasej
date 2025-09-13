using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblSlsUnit
    {
        public TblSlsUnit()
        {
            ImItemUnitFeatures = new HashSet<ImItemUnitFeature>();
            TblSalesOrderDtlgls = new HashSet<TblSalesOrderDtlgl>();
            TblSlsItemUnits = new HashSet<TblSlsItemUnit>();
            TblTransInDtls = new HashSet<TblTransInDtl>();
            TblTransReturnDtls = new HashSet<TblTransReturnDtl>();
            TblTransferDtls = new HashSet<TblTransferDtl>();
        }

        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public bool FUsed { get; set; }
        public bool IsSystem { get; set; }
        public string FDesc { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<ImItemUnitFeature> ImItemUnitFeatures { get; set; }
        public virtual ICollection<TblSalesOrderDtlgl> TblSalesOrderDtlgls { get; set; }
        public virtual ICollection<TblSlsItemUnit> TblSlsItemUnits { get; set; }
        public virtual ICollection<TblTransInDtl> TblTransInDtls { get; set; }
        public virtual ICollection<TblTransReturnDtl> TblTransReturnDtls { get; set; }
        public virtual ICollection<TblTransferDtl> TblTransferDtls { get; set; }
    }
}
