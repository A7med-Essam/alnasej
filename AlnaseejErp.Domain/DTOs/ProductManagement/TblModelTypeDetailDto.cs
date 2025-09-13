using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
    public class TblModelTypeDetailDto
    {
        public int Id { get; set; }
        public int ModelTypeId { get; set; }
        public string Name { get; set; }
        public string NameA { get; set; }
        public string ImageUrl { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreationDate { get; set; }

    }
    }
