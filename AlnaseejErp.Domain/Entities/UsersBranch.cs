using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class UsersBranch
    {
        public int FId { get; set; }
        public int? Branchid { get; set; }
        public int? Userid { get; set; }
        public bool? Active { get; set; }
    }
}
