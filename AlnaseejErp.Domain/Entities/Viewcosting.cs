using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Viewcosting
    {
        public int FId { get; set; }
        public DateTime FDate { get; set; }
        public int FStoreOut { get; set; }
        public int FSubStoreOut { get; set; }
        public int FItemId { get; set; }
        public int FeatureId { get; set; }
        public float Quantity { get; set; }
        public float? Cost { get; set; }
        public float TotalCost { get; set; }
        public bool FPosted { get; set; }
        public int FType { get; set; }
    }
}
