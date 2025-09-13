using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.MultiVendorEntities
{
    public partial class Module
    {
        public Module()
        {
            MultiVendorModules = new HashSet<MultiVendorModule>();
        }

        public int Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string ModuleCode { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDelete { get; set; }
        public DateTime? CreateionDate { get; set; }

        public virtual ICollection<MultiVendorModule> MultiVendorModules { get; set; }
    }
}
