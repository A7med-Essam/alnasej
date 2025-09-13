using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ProductionCapacity
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public int DailyCapacity { get; set; }
        public int DayDifference { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
