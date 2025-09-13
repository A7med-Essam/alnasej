using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewReturnReasonDetail
    {
        public int FBranchId { get; set; }
        public int FType { get; set; }
        public int ReturnDocId { get; set; }
        public DateTime? FDate { get; set; }
        public int FCustomerId { get; set; }
        public int Currency { get; set; }
        public float Rate { get; set; }
        public string FDesc { get; set; }
        public int ReasonId { get; set; }
        public decimal FValue { get; set; }
        public float FPrice { get; set; }
        public long FItemId { get; set; }
        public int FUnitId { get; set; }
        public float? Total { get; set; }
    }
}
