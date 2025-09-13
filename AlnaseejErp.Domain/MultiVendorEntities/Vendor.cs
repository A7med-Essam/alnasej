using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.MultiVendorEntities
{
    public partial class Vendor
    {
        public Vendor()
        {
            MultiVendorModules = new HashSet<MultiVendorModule>();
        }

        public int Id { get; set; }
        public Guid ConfigurationId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string CompanyName { get; set; }
        public string ImagePath { get; set; }
        public string Phone { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDelete { get; set; }
        public DateTime? CreateionDate { get; set; }

        public virtual ICollection<MultiVendorModule> MultiVendorModules { get; set; }
    }
}
