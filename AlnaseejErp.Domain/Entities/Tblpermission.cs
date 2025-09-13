using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Tblpermission
    {
        public int Permissionid { get; set; }
        public string Permissionname { get; set; }
        public string Description { get; set; }
        public int? Statusid { get; set; }
        public int? Headid { get; set; }
    }
}
