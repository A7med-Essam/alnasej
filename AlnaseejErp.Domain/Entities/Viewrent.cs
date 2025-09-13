using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Viewrent
    {
        public int ContractId { get; set; }
        public int ReturnDocId { get; set; }
        public DateTime ContractDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public long FItemId { get; set; }
        public int FUnitId { get; set; }
        public int FeatureId { get; set; }
        public float FRate { get; set; }
        public float FQuantity { get; set; }
        public float FPriceRent { get; set; }
        public int? DaysNumber { get; set; }
        public float? LineTotalNotMonthed { get; set; }
        public bool InvoicedBefore { get; set; }
        public int? DaysNumberMonthed { get; set; }
        public float? LineTotal { get; set; }
    }
}
