using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Tblpermissionhead
    {
        public int Headid { get; set; }
        public string Headname { get; set; }
        public string Headnamea { get; set; }
        public int? Headparentid { get; set; }
        public string Headurl { get; set; }
        public int? Statusid { get; set; }
        public string Sname { get; set; }
    }
}
