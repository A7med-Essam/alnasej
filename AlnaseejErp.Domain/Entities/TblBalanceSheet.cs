using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblBalanceSheet
    {
        public int Id { get; set; }
        public long FAccId { get; set; }
        public string FAccName { get; set; }
        public decimal FDebit { get; set; }
        public decimal FCredit { get; set; }
        public decimal FValue { get; set; }
        public int FType { get; set; }
    }
}
