using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewTotalSalesPayment
    {
        public DateTime? FDate { get; set; }
        public double? TotalSales { get; set; }
        public double? TotalSalesPos { get; set; }
        public decimal? TotalCustomerCreditPaymentAr { get; set; }
        public double? TotalCustomerCreditPaymentPos { get; set; }
        public decimal? TotalCustomerCashPaymentAr { get; set; }
        public double? TotalCustomerCashPaymentPos { get; set; }
        public double? NetSales { get; set; }
        public double? NetPaymentCredit { get; set; }
        public double? NetPaymentCash { get; set; }
        public double? NetPayment { get; set; }
        public int? FBranchId { get; set; }
        public int FInvId { get; set; }
    }
}
