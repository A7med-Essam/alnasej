using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement.Group
{
    public class PostGroupDto
    {
        public long FId { get; set; }
        public long? FParentGroup { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FDescription { get; set; }
        public bool IsMainGroup { get; set; }
    }
}
