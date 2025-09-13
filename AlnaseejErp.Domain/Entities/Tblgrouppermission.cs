using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Tblgrouppermission
    {
        public int Grouppermissionid { get; set; }
        public int? Groupid { get; set; }
        public int? Permissionid { get; set; }
    }
}
