using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.MultiVendor
{
  public  class ModuleDto
    {

        public int Id { get; set; }
        public string ModuleCode { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDelete { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public DateTime? CreateionDate { get; set; }
    }
}
