using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewBldOwnerStatement
    {
        public int BuyerTenant { get; set; }
        public int CustId { get; set; }
        public int FBuildingId { get; set; }
        public int FUnitId { get; set; }
        public int InstId { get; set; }
        public string FName { get; set; }
        public DateTime FDate { get; set; }
        public float? FVal { get; set; }
        public decimal? Paid { get; set; }
        public float? FRemain { get; set; }
        public float RentReturned { get; set; }
        public int Invoiced { get; set; }
        public int FType { get; set; }
        public int FOwnerId { get; set; }
    }
}
