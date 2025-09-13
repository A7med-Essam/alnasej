using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Tblcopy
    {
        public int FId { get; set; }
        public long InvId { get; set; }
        public string Fname { get; set; }
        public string FnameA { get; set; }
    }
}
