using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class DailyReport
    {
        public int DrId { get; set; }
        public DateTime? DrDate { get; set; }
        public int? DrStatus { get; set; }
        public long? DaRecord { get; set; }
        public long? DaType { get; set; }
    }
}
