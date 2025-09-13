using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VDistCompareSupperV
    {
        public int FId { get; set; }
        public int EmpId { get; set; }
        public string SupperVname { get; set; }
        public string SupperVnameA { get; set; }
        public long ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameA { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public string UnitNameA { get; set; }
        public int FYear { get; set; }
        public DateTime FDate { get; set; }
        public float PlnQuentity { get; set; }
        public float ActQntysUm { get; set; }
        public float PlnPrice { get; set; }
        public float ActPriceSum { get; set; }
        public int SupervisorId { get; set; }
        public int Period { get; set; }
    }
}
