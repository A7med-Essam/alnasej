
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.MultiVendor
{
     public class MultiVendorModuleDto
    {
        public int Id { get; set; }
        public int ModuleId { get; set; }
        public int CustomerId { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDelete { get; set; }
        public DateTime? CreateionDate { get; set; }
        public virtual ModuleDto Module { get; set; }
    }
}
