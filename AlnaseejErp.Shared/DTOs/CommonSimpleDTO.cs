using System;
using System.Collections.Generic;
using System.Text;

namespace AlnaseejErp.Shared.DTOs
{
    public class CommonSimpleDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public int ParentId { get; set; }
    }
}
