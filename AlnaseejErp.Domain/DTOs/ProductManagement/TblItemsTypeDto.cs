using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
    public class TblItemsTypeDto
    {
        public int Fid { get; set; }
        public string Fname { get; set; }
        public string FnameA { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
