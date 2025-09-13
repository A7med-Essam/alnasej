using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
    public class TblModelTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameA { get; set; }
        public bool? IsActive { get; set; } = true;
        public bool? IsDeleted { get; set; } = false;
        public DateTime? CreationDate { get; set; }= DateTime.Now;
  
    }
}
