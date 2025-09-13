using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ProductionMachine
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public float CostPerHour { get; set; }
        public float WorkingHours { get; set; }
        public int Alternative { get; set; }
        public string Description { get; set; }
        public int? AssetId { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
