using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Useritemgroupdtl
    {
        public int UigdId { get; set; }
        public int? UigdUigId { get; set; }
        public int? UgidItemgroup { get; set; }
        public int? UgidStatus { get; set; }
    }
}
