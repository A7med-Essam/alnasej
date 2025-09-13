using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Tblpermissionpagedtl
    {
        public int Dtlid { get; set; }
        public int? Tblpermissionheadid { get; set; }
        public int? Tblpagesfieldid { get; set; }
        public int? Status { get; set; }
    }
}
