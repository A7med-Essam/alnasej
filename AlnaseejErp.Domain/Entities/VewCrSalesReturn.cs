using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCrSalesReturn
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
    }
}
