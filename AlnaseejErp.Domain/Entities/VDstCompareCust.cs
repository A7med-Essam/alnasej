using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VDstCompareCust
    {
        public int PlanId { get; set; }
        public int FYear { get; set; }
        public int Period { get; set; }
        public int SlsCustTypeId { get; set; }
        public string CustTypeName { get; set; }
        public string CustTypeNameA { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameA { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public string UnitNameA { get; set; }
        public int Quantity { get; set; }
        public float ActQntysUm { get; set; }
        public float ItemValue { get; set; }
        public float ActPriceSum { get; set; }
        public DateTime FDate { get; set; }
    }
}
