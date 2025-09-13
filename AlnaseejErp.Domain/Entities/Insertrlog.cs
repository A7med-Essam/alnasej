using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Insertrlog
    {
        public int IloId { get; set; }
        public string IloIp { get; set; }
        public string IloOrderid { get; set; }
        public string IloAction { get; set; }
        public string IloUser { get; set; }
        public DateTime? IloTime { get; set; }
    }
}
