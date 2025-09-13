using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCrSalesReturnExpense
    {
        public DateTime FDate { get; set; }
        public long CurBranchId { get; set; }
        public double? SalesCash { get; set; }
        public double? SalesCredit { get; set; }
        public double? SalesDiscCash { get; set; }
        public double? SalesDiscCredit { get; set; }
        public double? ReturnCash { get; set; }
        public double? ReturnCredit { get; set; }
        public double? ReturnDiscCash { get; set; }
        public double? ReturnDiscCredit { get; set; }
        public double? ExpValue2 { get; set; }
        public double? ExpValue3 { get; set; }
        public double? ExpValue4 { get; set; }
        public double? ExpValue5 { get; set; }
    }
}
