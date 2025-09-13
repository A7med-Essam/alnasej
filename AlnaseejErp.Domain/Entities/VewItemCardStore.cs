using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewItemCardStore
    {
        public int TransId { get; set; }
        public int Route { get; set; }
        public long ItemId { get; set; }
        public DateTime TransDate { get; set; }
        public int TransType { get; set; }
        public float? SoldQny { get; set; }
        public float? TransferedQnty { get; set; }
        public float? ReturedQnty { get; set; }
        public float? RetSupp { get; set; }
        public float? Rate { get; set; }
        public string Description { get; set; }
        public int UnitId { get; set; }
        public int UnitSort { get; set; }
        public bool LastUnit { get; set; }
        public int CustomerId { get; set; }
        public int Store { get; set; }
    }
}
