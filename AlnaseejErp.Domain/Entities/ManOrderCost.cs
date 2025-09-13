using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManOrderCost
    {
        public int OrderId { get; set; }
        public int CostId { get; set; }
        public float FValue { get; set; }
        public string FDesc { get; set; }
        public float FValueActual { get; set; }
        public int ModelId { get; set; }
        public int BomSerial { get; set; }
    }
}
