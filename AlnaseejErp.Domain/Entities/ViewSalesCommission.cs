using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewSalesCommission
    {
        public int FInvId { get; set; }
        public DateTime FDate { get; set; }
        public long FItemCode { get; set; }
        public float FQuantity { get; set; }
        public decimal FPrice { get; set; }
        public float FDisc { get; set; }
        public decimal FDiscVal { get; set; }
        public float? Total { get; set; }
        public float FDiscount { get; set; }
        public float? TotalAfterDiscount { get; set; }
        public float ItemCommissionPerc { get; set; }
        public int EmployeeId { get; set; }
    }
}
