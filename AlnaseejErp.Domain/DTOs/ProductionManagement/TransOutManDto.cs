using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement
{
    public class TransOutManListItemDto
    {
        public int FId { get; set; }
        public long FTransDtlId { get; set; }
        public int PropertyId { get; set; }
        public float FValue { get; set; }
        public string Name { get; set; }
        public string NameA { get; set; }
    }
}
