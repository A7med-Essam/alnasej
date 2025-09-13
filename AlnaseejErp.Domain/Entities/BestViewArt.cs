using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class BestViewArt
    {
        public int FilmId { get; set; }
        public double? TotalExpense { get; set; }
        public float SharePercent { get; set; }
        public double? TotalExpensePartner { get; set; }
        public double? TotalPrePaid { get; set; }
        public double? Revenue { get; set; }
        public double? TotalRevenuePartner { get; set; }
        public double? PartnerNetValue { get; set; }
    }
}
