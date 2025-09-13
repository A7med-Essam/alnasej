using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.MultiVendorEntities
{
    public partial class MultiVendorModule
    {
        public int Id { get; set; }
        public int ModuleId { get; set; }
        public int VendorId { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDelete { get; set; }
        public DateTime? CreateionDate { get; set; }

        public virtual Module Module { get; set; }
        public virtual Vendor Vendor { get; set; }
    }
}
