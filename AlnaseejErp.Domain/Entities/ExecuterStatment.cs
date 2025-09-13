using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ExecuterStatment
    {
        public int ProductionContract { get; set; }
        public int ExecutionContract { get; set; }
        public int FilmId { get; set; }
        public int ExecuterId { get; set; }
        public double? Expense { get; set; }
        public float ExecutePercent { get; set; }
        public double? ExecuterTotalValue { get; set; }
        public int TypeId { get; set; }
    }
}
