using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblCollarOption
    {
        public int FId { get; set; }
        public string Options { get; set; }
        public string DescOption { get; set; }
        public int? CollarTypeId { get; set; }
        public int? UigId { get; set; }
        public string Link { get; set; }
        public bool? Active { get; set; }
        public bool? IsDeleted { get; set; }
        public string XmlValue { get; set; }
    }
}
