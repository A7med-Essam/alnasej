using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class SuppQurey
    {
        public long FId { get; set; }
        public string FNameA { get; set; }
        public string FGroupA { get; set; }
        public string FStoreA { get; set; }
        public string FSubStoreA { get; set; }
        public string FFetureA { get; set; }
        public float? FQuantity { get; set; }
        public DateTime? FExpDate { get; set; }
        public string FFeture { get; set; }
        public string FSubStore { get; set; }
        public string FGroup { get; set; }
        public string FStore { get; set; }
        public string FName { get; set; }
        public int FSupplierId { get; set; }
        public double? FPrice { get; set; }
        public string BatchNo { get; set; }
    }
}
