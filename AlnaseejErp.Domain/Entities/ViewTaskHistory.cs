using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewTaskHistory
    {
        public int JobOrderId { get; set; }
        public DateTime FDate { get; set; }
        public int EmpId { get; set; }
        public int BigJobCode { get; set; }
        public string BigJobName { get; set; }
        public float PreAssumedTime { get; set; }
        public float? CurHours { get; set; }
        public DateTime HistoryDate { get; set; }
        public int CarId { get; set; }
    }
}
