using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ArtExecuterStatment
    {
        public int Id { get; set; }
        public DateTime DocDate { get; set; }
        public int ProductionContract { get; set; }
        public int ExecutionContract { get; set; }
        public int FilmId { get; set; }
        public int ExecuterId { get; set; }
        public float Expense { get; set; }
        public float ExecutePercent { get; set; }
        public float? ExecuterValue { get; set; }
        public int TypeId { get; set; }
        public string Notes { get; set; }
    }
}
