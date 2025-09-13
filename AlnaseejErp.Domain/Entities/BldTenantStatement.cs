using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class BldTenantStatement
    {
        public DateTime DocDate { get; set; }
        public int DocId { get; set; }
        public int BuildingId { get; set; }
        public int UnitId { get; set; }
        public int TenantId { get; set; }
        public float Dept { get; set; }
        public float Credit { get; set; }
        public int CurId { get; set; }
        public float FRate { get; set; }
        public float LocalDept { get; set; }
        public float? LocalCredit { get; set; }
        public int TypeId { get; set; }
    }
}
