using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCarHistory
    {
        public int CarId { get; set; }
        public DateTime FDate { get; set; }
        public int ProcessId { get; set; }
        public int StatsId { get; set; }
        public string Reason { get; set; }
        public string FDesc { get; set; }
    }
}
