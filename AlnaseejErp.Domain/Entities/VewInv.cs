using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewInv
    {
        public int FInvId { get; set; }
        public DateTime FDate { get; set; }
        public double? InvTotal { get; set; }
        public decimal? Discount { get; set; }
        public double? Net { get; set; }
        public int FCustomerId { get; set; }
        public int FPathId { get; set; }
        public int FPlayer { get; set; }
        public float FDiscVal { get; set; }
        public string FDescription { get; set; }
        public double? Tax { get; set; }
    }
}
