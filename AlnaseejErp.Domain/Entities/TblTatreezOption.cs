using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTatreezOption
    {
        public int FId { get; set; }
        public string Options { get; set; }
        public string DescOption { get; set; }
        public string Link { get; set; }
        public double? Price { get; set; }
        public bool? Active { get; set; }
        public int? UigId { get; set; }
        public bool? IsDeleted { get; set; }
        public string XmlValue { get; set; }
    }
}
