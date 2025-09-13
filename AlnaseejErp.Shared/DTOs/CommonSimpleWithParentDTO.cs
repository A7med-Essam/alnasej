using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Shared.DTOs
{
    public class CommonSimpleWithParentDTO: CommonSimpleDTO
    {
        public long ParentId { get; set; }
    }
}
